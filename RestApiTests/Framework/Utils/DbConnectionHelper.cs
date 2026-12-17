using Aquality.Selenium.Core.Logging;
using DotNetEnv;

namespace DatabaseOrmRestApiTests.Framework.Utils
{
    public class DbConnectionHelper
    {
        private static readonly Lazy<string> connectionString = new Lazy<string>(BuildConnectionString);

        static DbConnectionHelper()
        {
            Env.Load();
        }

        public static string ConnectionString => connectionString.Value;

        private static string BuildConnectionString()
        {
            var password = Environment.GetEnvironmentVariable("DB_PASSWORD");
            if (string.IsNullOrEmpty(password))
            {
                throw new InvalidOperationException("DB_PASSWORD environment variable not set.");
            }
            var connectString = $"Server={Configuration.DatabaseConfig.Server};Port={Configuration.DatabaseConfig.Port};User Id={Configuration.DatabaseConfig.Username};Password={password};Database={Configuration.DatabaseConfig.Database};";
            Logger.Instance.Info($"Connect string: {connectString}");
            return connectString;
        }
    }
}
