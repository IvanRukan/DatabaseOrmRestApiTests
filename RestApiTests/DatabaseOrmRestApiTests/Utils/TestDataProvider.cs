using Aquality.Selenium.Core.Logging;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects;
using System.Text.Json;

namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Utils
{
    public static class TestDataProvider
    {
        private const string DataFileName = "testData.json";
        private const string ResourcesFolder = "Resources";
        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };
        private static readonly Lazy<TestData> testData = new Lazy<TestData>(LoadTestData);
        public static TestData TestData => testData.Value;

        private static TestData LoadTestData()
        {
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ResourcesFolder, DataFileName);
            Logger.Instance.Info($"Loading test data from {filePath}");
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<TestData>(json, options);
        }
    }
}
