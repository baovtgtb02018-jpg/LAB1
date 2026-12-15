param(
    [switch]$RunTest,
    [switch]$Open
)

$ErrorActionPreference = "Stop"
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8

$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$searchRoot = $scriptDir
$csproj = Get-ChildItem -Path $searchRoot -Filter "CafePolyAutomationTest.csproj" -Recurse | Select-Object -First 1

if (-not $csproj) {
    $parentDir = Split-Path -Parent $scriptDir
    if ($parentDir) {
        $csproj = Get-ChildItem -Path $parentDir -Filter "CafePolyAutomationTest.csproj" -Recurse | Select-Object -First 1
        if ($csproj) { $searchRoot = $parentDir }
    }
}

if (-not $csproj) {
    Write-Host "Khong tim thay file CafePolyAutomationTest.csproj trong thu muc!" -ForegroundColor Red
    exit 1
}

$projectDir = $csproj.DirectoryName
$resultsDir = Join-Path $projectDir "TestResults"
if (-not (Test-Path $resultsDir)) { New-Item -ItemType Directory -Path $resultsDir | Out-Null }

$dataDir = Join-Path $projectDir "Data"
$testCasesJsonPath = Join-Path $dataDir "test_cases.json"
$appSettingsPath = Join-Path $projectDir "appsettings.json"
$reportGenProj = Join-Path (Join-Path $searchRoot "ReportGenerator") "ReportGenerator.csproj"

$runStamp = Get-Date -Format "dd-MM-yyyy_HH'h'mm'p'ss's'"
$runDateTimeDisplay = Get-Date -Format "dd/MM/yyyy HH:mm:ss"
$trxName = "TestReport_$runStamp.trx"
$trxPath = Join-Path $resultsDir $trxName
$logPath = Join-Path $resultsDir ("NhatKy_" + $runStamp + ".log")

# Chi don dep thu muc rac tam thoi sinh ra boi TRX; GIU NGUYEN cac file bao cao & log cu
function Clear-ResultsJunk {
    Get-ChildItem -Path $resultsDir -Directory -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -match '^.+_\d{4}-\d{2}-\d{2}_\d{2}_\d{2}_\d{2}$' -or $_.Name -like 'DELL_*' -or $_.Name -eq 'In' } |
        Remove-Item -Recurse -Force -ErrorAction SilentlyContinue
}
Clear-ResultsJunk

function Write-Log {
    param([string]$Message)
    $line = "[{0}] {1}" -f (Get-Date -Format "yyyy-MM-dd HH:mm:ss.fff"), $Message
    Add-Content -Path $logPath -Value $line -Encoding UTF8
    Write-Host $Message
}

Write-Log "=== BAT DAU QUY TRINH KIEM THU & XUAT BAO CAO CAFEPOLY ==="
Write-Log "Project: $($csproj.FullName)"

if ($RunTest) {
    Write-Log "Dang chay kiem thu tu dong (dotnet test)..."
    if (Test-Path $trxPath) { Remove-Item $trxPath -Force }

    # Khong truyen --settings de kiem chung RunSettingsFilePath trong .csproj
    $dotnetArgs = @("test", $csproj.FullName, "--filter", "FullyQualifiedName!~TC23", "--logger", "trx;LogFileName=$trxName", "--results-directory", $resultsDir)

    $testOutput = & dotnet @dotnetArgs 2>&1
    foreach ($line in $testOutput) {
        Add-Content -Path $logPath -Value $line.ToString() -Encoding UTF8
        Write-Host $line
    }
    $exitCode = $LASTEXITCODE
    Write-Log "dotnet test ket thuc voi ma thoat: $exitCode"
    Clear-ResultsJunk
}

if (-not (Test-Path $trxPath)) {
    $latestTrx = Get-ChildItem -Path $resultsDir -Filter "*.trx" -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    if ($latestTrx) {
        $trxPath = $latestTrx.FullName
    } else {
        Write-Log "LOI: Chua co file ket qua .trx. Hay chay voi tham so -RunTest!"
        exit 1
    }
}

Write-Log "Doc ket qua tu TRX: $trxPath"

# Load config & test case metadata
$appConfig = @{
    BaseUrl     = "http://cafepoly.runasp.net"
    Browser     = "chrome"
    Environment = "cafepoly.runasp.net"
    ProjectName = "CafePolyAutomationTest"
    GroupName   = "Cafe Nhóm 6"
}
if (Test-Path $appSettingsPath) {
    $parsedCfg = Get-Content -Path $appSettingsPath -Raw -Encoding UTF8 | ConvertFrom-Json
    if ($parsedCfg.BaseUrl) { $appConfig.BaseUrl = $parsedCfg.BaseUrl }
    if ($parsedCfg.Browser) { $appConfig.Browser = $parsedCfg.Browser }
    if ($parsedCfg.Environment) { $appConfig.Environment = $parsedCfg.Environment }
    if ($parsedCfg.ProjectName) { $appConfig.ProjectName = $parsedCfg.ProjectName }
    if ($parsedCfg.GroupName) { $appConfig.GroupName = $parsedCfg.GroupName }
}

$tcMetaMap = @{}
if (Test-Path $testCasesJsonPath) {
    $tcList = Get-Content -Path $testCasesJsonPath -Raw -Encoding UTF8 | ConvertFrom-Json
    foreach ($tc in $tcList) {
        $tcMetaMap[$tc.MethodName] = $tc
    }
}

[xml]$trxXml = Get-Content -Path $trxPath -Encoding UTF8
$ns = New-Object System.Xml.XmlNamespaceManager($trxXml.NameTable)
$ns.AddNamespace("t", "http://microsoft.com/schemas/VisualStudio/TeamTest/2010")

# Map testId -> className & description from TestDefinitions
$classMap = @{}
$defDescMap = @{}
$unitTests = $trxXml.SelectNodes("//t:TestDefinitions/t:UnitTest", $ns)
foreach ($ut in $unitTests) {
    $utId = $ut.id
    $tm = $ut.SelectSingleNode("t:TestMethod", $ns)
    if ($tm -and $tm.className) {
        $className = ($tm.className -split ",")[0].Trim()
        $classMap[$utId] = $className
    }
    $descNode = $ut.SelectSingleNode("t:Description", $ns)
    if ($descNode -and $descNode.InnerText) {
        $defDescMap[$utId] = $descNode.InnerText.Trim()
    }
}

$results = $trxXml.SelectNodes("//t:UnitTestResult", $ns) | Sort-Object testName
$counters = $trxXml.SelectSingleNode("//t:ResultSummary/t:Counters", $ns)
$timesNode = $trxXml.SelectSingleNode("//t:Times", $ns)

$total = [int]$counters.total
$passed = [int]$counters.passed
$failed = [int]$counters.failed
$other = $total - $passed - $failed
if ($other -lt 0) { $other = 0 }
$passRate = if ($total -gt 0) { [math]::Round(($passed / $total) * 100, 2) } else { 0 }
$startTimeDisplay = if ($timesNode -and $timesNode.start) {
    try { ([DateTimeOffset]::Parse($timesNode.start)).ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss") } catch { $runDateTimeDisplay }
} else {
    $runDateTimeDisplay
}

function Format-FriendlyErrorMessage {
    param([string]$RawError)
    if ([string]::IsNullOrWhiteSpace($RawError)) { return "" }

    if ($RawError -match "NoSuchElementException|Unable to locate element") {
        $elName = "cần kiểm tra"
        if ($RawError -match '"selector"\s*:\s*"([^"]+)"') {
            $elName = $Matches[1].Trim()
        } elseif ($RawError -match 'Unable to locate element:\s*([^\r\n;]+)') {
            $elName = $Matches[1].Trim()
        }
        return "Không tìm thấy nút/phần tử '$elName' trên trang (trang web tải chậm hoặc giao diện đã thay đổi)."
    }

    if ($RawError -match "WebDriverTimeoutException|Timed out|Timeout") {
        return "Quá thời gian chờ tải trang/phần tử (Timeout) do mạng chậm hoặc server phản hồi lâu."
    }

    if ($RawError -match "SqlException") {
        return "Lỗi kết nối hoặc truy vấn cơ sở dữ liệu SQL Server."
    }

    if ($RawError -match "AssertionException|Assert\.That" -or ($RawError -match "Expected:" -and $RawError -match "But was:")) {
        if ($RawError -match "Expected:\s*([^\r\n]+)" -and $RawError -match "But was:\s*([^\r\n]+)") {
            $expMatch = [regex]::Match($RawError, "Expected:\s*([^\r\n]+)")
            $wasMatch = [regex]::Match($RawError, "But was:\s*([^\r\n]+)")
            return "Kết quả không khớp kỳ vọng (Mong đợi: $($expMatch.Groups[1].Value.Trim()) | Thực tế: $($wasMatch.Groups[1].Value.Trim()))."
        }
        return "Kết quả thực tế không khớp với kết quả mong đợi."
    }

    $cleaned = [regex]::Replace($RawError, "\(Session info:.*?\)", "", [System.Text.RegularExpressions.RegexOptions]::Singleline).Trim()
    $firstLine = ($cleaned -split "`r?`n" | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Select-Object -First 1)
    if ($firstLine) { return $firstLine.Trim() }
    return "Kiểm thử thất bại do lỗi không xác định."
}

$sqlStatus = "Chưa kiểm tra / Bỏ qua"
$rows = @()
$totalSeconds = 0.0
foreach ($res in $results) {
    $testName = $res.testName
    $outcome = $res.outcome
    $testDateTime = if ($res.startTime) {
        try { ([DateTimeOffset]::Parse($res.startTime)).ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss") } catch { $startTimeDisplay }
    } else {
        $startTimeDisplay
    }
    $durationStr = $res.duration
    $durSec = 0.0
    if ($durationStr) {
        try {
            $ts = [TimeSpan]::Parse($durationStr)
            $durSec = [math]::Round($ts.TotalSeconds, 2)
        } catch {
            $durSec = 0.0
        }
    }
    $totalSeconds += $durSec

    $errNode = $res.SelectSingleNode("t:Output/t:ErrorInfo/t:Message", $ns)
    $errMsg = if ($errNode) { $errNode.InnerText.Trim() } else { "" }

    $stdOutNode = $res.SelectSingleNode("t:Output/t:StdOut", $ns)
    $stdOut = if ($stdOutNode) { $stdOutNode.InnerText } else { "" }

    $actualFromStdOut = ""
    $metaUseCase = ""
    $metaTestType = ""
    $metaDesc = ""
    $screenshotRel = ""

    foreach ($line in ($stdOut -split "`r?`n")) {
        $trimmed = $line.Trim()
        if ($trimmed -match "^ACTUAL:\s*(.+)$") { $actualFromStdOut = $Matches[1].Trim() }
        elseif ($trimmed -match "^META_USECASE:\s*(.+)$") { $metaUseCase = $Matches[1].Trim() }
        elseif ($trimmed -match "^META_TESTTYPE:\s*(.+)$") { $metaTestType = $Matches[1].Trim() }
        elseif ($trimmed -match "^META_DESCRIPTION:\s*(.+)$") { $metaDesc = $Matches[1].Trim() }
        elseif ($trimmed -match "^SCREENSHOT:\s*(.+)$") { $screenshotRel = $Matches[1].Trim() }
        elseif ($trimmed -match "^DB:\s*Ket noi SQL Server thanh cong\s*\(Database=([^)]+)\)") {
            $sqlStatus = "Đã kết nối ($($Matches[1]))"
        } elseif ($trimmed -match "^DB:\s*(.+)$" -and $sqlStatus -eq "Chưa kiểm tra / Bỏ qua") {
            if ($trimmed -match "Bo qua|chua cau hinh|placeholder") {
                $sqlStatus = "Chưa cấu hình (Bỏ qua)"
            }
        }
    }

    if ([string]::IsNullOrWhiteSpace($screenshotRel)) {
        $candidatePng = Join-Path (Join-Path $resultsDir "Screenshots") ($testName + ".png")
        if (Test-Path $candidatePng) {
            $screenshotRel = "Screenshots/$testName.png"
        }
    }

    $friendlyErr = Format-FriendlyErrorMessage $errMsg
    $actualResult = if (-not [string]::IsNullOrWhiteSpace($actualFromStdOut)) {
        $actualFromStdOut
    } elseif ($friendlyErr) {
        $friendlyErr
    } else {
        "$outcome (NUnit)"
    }

    $className = if ($classMap.ContainsKey($res.testId)) { $classMap[$res.testId] } else { "CafePolyAutomationTest.Tests" }
    $meta = if ($tcMetaMap.ContainsKey($testName)) { $tcMetaMap[$testName] } else { $null }

    # Uu tien test_cases.json, fallback ve NUnit Attributes trong .trx
    $tcId = if ($meta -and $meta.Id) { $meta.Id } else { ($testName -split "_")[0] }
    $useCase = if ($meta -and $meta.UseCase) { $meta.UseCase } elseif ($metaUseCase) { $metaUseCase } else { ($className -split "\.")[-1] }
    $testType = if ($meta -and $meta.TestType) { $meta.TestType } elseif ($metaTestType) { $metaTestType } else { "Positive" }
    $section = if ($meta -and $meta.Section) { $meta.Section } else { ($className -split "\.")[-1] }
    $displayName = if ($meta -and $meta.TestName) { $meta.TestName } else { $testName }
    $precond = if ($meta -and $meta.Precondition) { $meta.Precondition } else { "Web CafePoly đang chạy tại $($appConfig.BaseUrl)." }
    $steps = if ($meta -and $meta.Steps) { $meta.Steps } else { "Thực thi kịch bản kiểm thử tự động $testName." }
    $expected = if ($meta -and $meta.ExpectedResult) {
        $meta.ExpectedResult
    } elseif ($metaDesc) {
        $metaDesc
    } elseif ($defDescMap.ContainsKey($res.testId)) {
        $defDescMap[$res.testId]
    } else {
        "Đạt yêu cầu kiểm thử."
    }

    $rows += [PSCustomObject]@{
        ClassName      = $className
        Id             = $tcId
        UseCase        = $useCase
        TestType       = $testType
        Section        = $section
        TestName       = $displayName
        Precondition   = $precond
        Steps          = $steps
        ExpectedResult = $expected
        ActualResult   = $actualResult
        TestDateTime   = $testDateTime
        Outcome        = $outcome
        DurationSec    = $durSec
        ErrorMessage   = $errMsg
        Screenshot     = $screenshotRel
    }
}

$totalSecondsRounded = [math]::Round($totalSeconds, 1)
$distinctClasses = ($rows | Select-Object -ExpandProperty ClassName -Unique)
$classCount = @($distinctClasses).Count

# ==================== 1. XUAT TESTREPORT_<STAMP>.HTML ====================
$htmlPath = Join-Path $resultsDir "TestReport_$runStamp.html"
Write-Log "Dang tao bao cao HTML: $htmlPath"

function Escape-Html {
    param([string]$Text)
    if ([string]::IsNullOrEmpty($Text)) { return "" }
    return [System.Net.WebUtility]::HtmlEncode($Text)
}

$groupsHtml = New-Object System.Text.StringBuilder
$sttCounter = 1
foreach ($cls in ($distinctClasses | Sort-Object)) {
    $clsRows = $rows | Where-Object { $_.ClassName -eq $cls }
    [void]$groupsHtml.AppendLine("<div class='class-section'>")
    [void]$groupsHtml.AppendLine("  <div class='class-header'>$(Escape-Html $cls)</div>")
    [void]$groupsHtml.AppendLine("  <table>")
    [void]$groupsHtml.AppendLine("    <thead><tr><th style='width:3%'>STT</th><th style='width:5%'>Mã</th><th style='width:11%'>Use Case</th><th style='width:6%'>Loại</th><th style='width:13%'>Ca kiểm thử</th><th style='width:15%'>Kết quả mong đợi</th><th style='width:17%'>Kết quả thực tế</th><th style='width:10%'>Ngày &amp; Giờ test</th><th style='width:7%'>Trạng thái</th><th style='width:4%'>Giây</th><th style='width:9%'>Ảnh chụp</th></tr></thead>")
    [void]$groupsHtml.AppendLine("    <tbody>")
    foreach ($r in $clsRows) {
        $rowCls = if ($r.Outcome -eq "Passed") { "row-pass" } else { "row-fail" }
        $typeBadge = if ($r.TestType -eq "Negative") { "<span class='badge badge-neg'>Negative</span>" } else { "<span class='badge badge-pos'>Positive</span>" }
        $shotHtml = if ($r.Screenshot) {
            "<a href='$(Escape-Html $r.Screenshot)' target='_blank'><img class='thumb' src='$(Escape-Html $r.Screenshot)' alt='$(Escape-Html $r.Id)' /></a>"
        } else {
            "<span class='muted'>N/A</span>"
        }

        [void]$groupsHtml.AppendLine("      <tr class='$rowCls'>")
        [void]$groupsHtml.AppendLine("        <td>$sttCounter</td>")
        [void]$groupsHtml.AppendLine("        <td><strong>$(Escape-Html $r.Id)</strong></td>")
        [void]$groupsHtml.AppendLine("        <td>$(Escape-Html $r.UseCase)</td>")
        [void]$groupsHtml.AppendLine("        <td>$typeBadge</td>")
        [void]$groupsHtml.AppendLine("        <td><strong>$(Escape-Html $r.TestName)</strong></td>")
        [void]$groupsHtml.AppendLine("        <td>$(Escape-Html $r.ExpectedResult)</td>")
        [void]$groupsHtml.AppendLine("        <td>$(Escape-Html $r.ActualResult)</td>")
        [void]$groupsHtml.AppendLine("        <td>$(Escape-Html $r.TestDateTime)</td>")
        [void]$groupsHtml.AppendLine("        <td class='status-cell'>$(Escape-Html $r.Outcome)</td>")
        [void]$groupsHtml.AppendLine("        <td>$($r.DurationSec)</td>")
        [void]$groupsHtml.AppendLine("        <td>$shotHtml</td>")
        [void]$groupsHtml.AppendLine("      </tr>")
        $sttCounter++
    }
    [void]$groupsHtml.AppendLine("    </tbody>")
    [void]$groupsHtml.AppendLine("  </table>")
    [void]$groupsHtml.AppendLine("</div>")
}

$htmlContent = @"
<!DOCTYPE html>
<html lang="vi">
<head>
  <meta charset="utf-8" />
  <title>Test Report - $($appConfig.ProjectName)</title>
  <style>
    * { box-sizing: border-box; }
    body { font-family: 'Segoe UI', Arial, sans-serif; margin: 0; padding: 24px 28px; background: #f8fafc; color: #1e293b; }
    .container { max-width: 1360px; margin: 0 auto; }
    h1 { margin: 0 0 6px 0; font-size: 28px; color: #0f172a; }
    .subtitle { font-size: 13px; color: #475569; margin-bottom: 20px; line-height: 1.5; }
    .cards { display: grid; grid-template-columns: repeat(6, 1fr); gap: 12px; margin-bottom: 24px; }
    .card { background: #fff; border: 1px solid #e2e8f0; border-radius: 10px; padding: 14px 16px; box-shadow: 0 1px 2px rgba(0,0,0,0.03); }
    .card-label { font-size: 12px; color: #64748b; margin-bottom: 6px; }
    .card-value { font-size: 24px; font-weight: 700; color: #0f172a; }
    .card-pass .card-value { color: #15803d; }
    .card-fail .card-value { color: #b91c1c; }
    .class-section { background: #fff; border: 1px solid #e2e8f0; border-radius: 10px; overflow: hidden; margin-bottom: 18px; page-break-inside: avoid; }
    .class-header { background: #e2e8f0; padding: 10px 14px; font-weight: 700; font-size: 14px; color: #1e293b; }
    table { width: 100%; border-collapse: collapse; font-size: 12.5px; }
    th, td { padding: 8px 10px; text-align: left; border-top: 1px solid #e2e8f0; vertical-align: top; word-break: break-word; }
    th { background: #f1f5f9; font-weight: 600; color: #334155; }
    .row-pass { background: #f0fdf4; }
    .row-pass .status-cell { color: #15803d; font-weight: 700; }
    .row-fail { background: #fef2f2; }
    .row-fail .status-cell { color: #b91c1c; font-weight: 700; }
    .badge { display: inline-block; padding: 2px 7px; border-radius: 999px; font-size: 11px; font-weight: 600; }
    .badge-pos { background: #dbeafe; color: #1d4ed8; }
    .badge-neg { background: #fef3c7; color: #b45309; }
    .thumb { width: 96px; height: auto; border: 1px solid #cbd5e1; border-radius: 4px; display: block; }
    .muted { color: #94a3b8; font-size: 11px; }
    @media print {
      body { background: #fff; padding: 8px; }
      .cards { grid-template-columns: repeat(6, 1fr); }
    }
  </style>
</head>
<body>
  <div class="container">
    <h1>Test Report</h1>
    <div class="subtitle">
      <strong>$(Escape-Html $appConfig.ProjectName)</strong> | $(Escape-Html $appConfig.GroupName) | URL: $(Escape-Html $appConfig.BaseUrl)<br />
      Ngày giờ chạy: $(Escape-Html $startTimeDisplay) | Trạng thái SQL Server: $(Escape-Html $sqlStatus) | Môi trường: $(Escape-Html $appConfig.Environment) | Trình duyệt: $(Escape-Html $appConfig.Browser)
    </div>
    <div class="cards">
      <div class="card"><div class="card-label">Test Classes</div><div class="card-value">$classCount</div></div>
      <div class="card"><div class="card-label">Test Cases</div><div class="card-value">$total</div></div>
      <div class="card card-pass"><div class="card-label">Passed</div><div class="card-value">$passed</div></div>
      <div class="card card-fail"><div class="card-label">Failed</div><div class="card-value">$failed</div></div>
      <div class="card"><div class="card-label">Other</div><div class="card-value">$other</div></div>
      <div class="card"><div class="card-label">Tổng thời gian ca (s)</div><div class="card-value">$totalSecondsRounded</div></div>
    </div>
    $($groupsHtml.ToString())
  </div>
</body>
</html>
"@
Set-Content -Path $htmlPath -Value $htmlContent -Encoding UTF8

# ==================== 2. XUAT TESTREPORT_<STAMP>.PDF (CROSS-PLATFORM) ====================
$pdfPath = Join-Path $resultsDir "TestReport_$runStamp.pdf"
Write-Log "Dang xuat bao cao PDF tu HTML: $pdfPath"

$pdfBrowser = $null
if ($IsLinux -or $IsMacOS) {
    $linuxBrowsers = @("google-chrome", "chromium", "chromium-browser", "microsoft-edge")
    foreach ($cmd in $linuxBrowsers) {
        $found = Get-Command $cmd -ErrorAction SilentlyContinue
        if ($found) { $pdfBrowser = $found.Source; break }
    }
} else {
    $winCandidates = @(
        (Join-Path ${env:ProgramFiles(x86)} "Microsoft/Edge/Application/msedge.exe"),
        (Join-Path ${env:ProgramFiles} "Microsoft/Edge/Application/msedge.exe"),
        (Join-Path ${env:ProgramFiles} "Google/Chrome/Application/chrome.exe"),
        (Join-Path ${env:ProgramFiles(x86)} "Google/Chrome/Application/chrome.exe")
    )
    $pdfBrowser = $winCandidates | Where-Object { Test-Path $_ } | Select-Object -First 1
}

if ($pdfBrowser) {
    $htmlUri = ([System.Uri]$htmlPath).AbsoluteUri
    & $pdfBrowser --headless --disable-gpu --no-sandbox --no-pdf-header-footer "--print-to-pdf=$pdfPath" $htmlUri | Out-Null
    Start-Sleep -Milliseconds 800
    if (Test-Path $pdfPath) {
        Write-Log "Xuat PDF thanh cong: $pdfPath"
    } else {
        Write-Log "CANH BAO: Trinh duyet khong tao duoc file PDF."
    }
} else {
    Write-Log "CANH BAO: Khong tim thay Chrome/Edge/Chromium de xuat PDF."
}

# ==================== 3. XUAT TESTREPORT_<STAMP>.XLSX (CLOSEDXML CROSS-PLATFORM) ====================
$excelPath = Join-Path $resultsDir "TestReport_$runStamp.xlsx"
$tempJsonPath = Join-Path $resultsDir "_report_payload.json"
Write-Log "Dang xuat bao cao Excel (ClosedXML 13 cot): $excelPath"

$payload = [PSCustomObject]@{
    Title    = "TEST CASE & KẾT QUẢ - $($appConfig.ProjectName.ToUpper())"
    Subtitle = "$($appConfig.GroupName) | URL: $($appConfig.BaseUrl) | Ngày giờ chạy: $startTimeDisplay | SQL Server: $sqlStatus | Tổng: $total | Passed: $passed | Failed: $failed | Tỷ lệ: $passRate%"
    Rows     = $rows
}

$payload | ConvertTo-Json -Depth 6 | Set-Content -Path $tempJsonPath -Encoding UTF8

try {
    & dotnet run --project $reportGenProj -- $tempJsonPath $excelPath
    if ($LASTEXITCODE -ne 0) {
        throw "ReportGenerator ket thuc voi ma loi $LASTEXITCODE"
    }
    Write-Log "Xuat Excel thanh cong: $excelPath"
} finally {
    if (Test-Path $tempJsonPath) { Remove-Item $tempJsonPath -Force }
}

Write-Log "=== HOAN TAT: $passed/$total Passed ($passRate%) ==="

if ($Open) {
    Start-Process $htmlPath
    Start-Process $excelPath
}
