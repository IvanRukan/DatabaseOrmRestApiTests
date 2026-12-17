namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects
{
    public class User
    {
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required string Username { get; set; }
        public required string Email { get; set; }
        public required Address Address { get; set; }
        public required string Phone { get; set; }
        public required string Website { get; set; }
        public required Company Company { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not User other)
            {
                return false;
            }
            return Id == other.Id &&
                   Name == other.Name &&
                   Username == other.Username &&
                   Email == other.Email &&
                   Phone == other.Phone &&
                   Website == other.Website &&
                   Equals(Address, other.Address) &&
                   Equals(Company, other.Company);
        }

        public override int GetHashCode() => HashCode.Combine(Id, Name, Username, Email, Phone, Website, Address, Company);
    }
}
