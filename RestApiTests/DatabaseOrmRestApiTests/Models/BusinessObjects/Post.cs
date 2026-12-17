namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects
{
    public class Post
    {
        public required int? Id { get; set; }
        public required int UserId { get; set; }
        public required string? Title { get; set; }
        public required string? Body { get; set; }
    }
}
