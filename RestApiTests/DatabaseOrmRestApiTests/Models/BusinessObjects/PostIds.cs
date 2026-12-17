namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects
{
    public class PostIds
    {
        public required int Existing { get; set; }
        public required int NonExisting { get; set; }
        public required int UserIdForCreation { get; set; }
        public required int PostUserId { get; set; }
    }
}
