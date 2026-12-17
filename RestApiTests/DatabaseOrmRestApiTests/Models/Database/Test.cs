namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.Database
{
    public class Test
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int StatusId { get; set; }
        public string MethodName { get; set; }
        public int ProjectId { get; set; }
        public int SessionId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string Env { get; set; }
        public string Browser { get; set; }
        public int AuthorId { get; set; }

        public override bool Equals(object? obj)
        {
            return obj is Test test &&
                   Id == test.Id &&
                   Name == test.Name &&
                   StatusId == test.StatusId &&
                   MethodName == test.MethodName &&
                   ProjectId == test.ProjectId &&
                   SessionId == test.SessionId &&
                   StartTime == test.StartTime &&
                   EndTime == test.EndTime &&
                   Env == test.Env &&
                   Browser == test.Browser &&
                   AuthorId == test.AuthorId;
        }

        public override int GetHashCode()
        {
            HashCode hash = new HashCode();
            hash.Add(Id);
            hash.Add(Name);
            hash.Add(StatusId);
            hash.Add(MethodName);
            hash.Add(ProjectId);
            hash.Add(SessionId);
            hash.Add(StartTime);
            hash.Add(EndTime);
            hash.Add(Env);
            hash.Add(Browser);
            hash.Add(AuthorId);
            return hash.ToHashCode();
        }
    }
}
