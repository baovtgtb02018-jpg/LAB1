// Bật chạy song song toàn bộ test (Bài 6)
// Mỗi test method sẽ chạy trên một thread riêng với IWebDriver độc lập thông qua ThreadLocal
[assembly: Parallelizable(ParallelScope.All)]
[assembly: LevelOfParallelism(3)]
