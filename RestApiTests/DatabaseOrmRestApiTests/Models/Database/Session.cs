namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database
{
    public class Session
    {
        public required int Id { get; set; }
        public required string SessionKey { get; set; }
        public DateTime? CreatedTime { get; set; }
        public required int BuildNumber { get; set; }
    }
}
