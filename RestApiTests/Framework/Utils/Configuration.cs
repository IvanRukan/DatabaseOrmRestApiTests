using Aquality.Selenium.Core.Logging;
using DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database;
using DatabaseOrmRestApiTests.Framework.Models;
using System.Text.Json;

namespace DatabaseOrmRestApiTests.Framework.Utils
{
    public static class Configuration
    {
        private const string DatabaseConfigFileName = "databaseConfig.json";
        private const string ApiConfigFileName = "projectConfig.json";
        private const string TestRepositoriesConfigFileName = "repositoriesConfig.json";
        private const string ResourcesFolder = "Resources";
        private static readonly JsonSerializerOptions options = new()
        {
            PropertyNameCaseInsensitive = true
        };
        private static readonly Lazy<ApiConfig> apiConfig = new Lazy<ApiConfig>(LoadConfig<ApiConfig>(ApiConfigFileName));
        private static readonly Lazy<DatabaseConfig> databaseConfig = new Lazy<DatabaseConfig>(LoadConfig<DatabaseConfig>(DatabaseConfigFileName));
        private static readonly Lazy<RepositoriesConfig> repositoriesConfig = new Lazy<RepositoriesConfig>(LoadConfig<RepositoriesConfig>(TestRepositoriesConfigFileName));

        public static ApiConfig ApiConfig => apiConfig.Value;
        public static DatabaseConfig DatabaseConfig => databaseConfig.Value;
        public static RepositoriesConfig RepositoriesConfig => repositoriesConfig.Value;

        private static T LoadConfig<T>(string fileName)
        {
            var filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ResourcesFolder, fileName);
            Logger.Instance.Info($"Loading config from {filePath}");
            var json = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<T>(json, options);
        }
    }
}
