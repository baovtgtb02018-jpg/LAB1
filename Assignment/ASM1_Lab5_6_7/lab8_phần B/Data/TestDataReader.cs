using System.Text.Json;

namespace Lab8Capstone.Data
{
    public static class TestDataReader
    {
        private static readonly Lazy<TestDataRoot> _dataInstance = new(LoadData);

        public static TestDataRoot Data => _dataInstance.Value;

        public static IEnumerable<TestCaseData> GetInvalidLoginCases()
        {
            foreach (InvalidLoginCase item in Data.InvalidLoginCases)
            {
                yield return new TestCaseData(item).SetName($"Login_Invalid_{item.CaseName}");
            }
        }

        private static TestDataRoot LoadData()
        {
            string filePath = Path.Combine(AppContext.BaseDirectory, "Data", "TestData.json");

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Test data file not found at: {filePath}");
            }

            string json = File.ReadAllText(filePath);
            JsonSerializerOptions options = new()
            {
                PropertyNameCaseInsensitive = true
            };

            return JsonSerializer.Deserialize<TestDataRoot>(json, options)
                ?? throw new InvalidOperationException("Cannot deserialize Data/TestData.json.");
        }
    }
}
