namespace DatabaseOrmRestApiTests.Framework.Models
{
    public class DatabaseConfig
    {
        public required string Server { get; set; }
        public required int Port { get; set; }
        public required string Database { get; set; }
        public required string Username { get; set; }
    }
}
