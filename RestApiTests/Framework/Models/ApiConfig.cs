namespace DatabaseOrmRestApiTests.Framework.Models
{
    public class ApiConfig
    {
        public required string BaseUrl { get; set; }
        public required GenerationConfig Generation { get; set; }
    }
}
