namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects
{
    public class Company
    {
        public required string Name { get; set; }
        public required string CatchPhrase { get; set; }
        public required string Bs { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not Company other)
            {
                return false;
            }
            return Name == other.Name &&
                   CatchPhrase == other.CatchPhrase &&
                   Bs == other.Bs;
        }

        public override int GetHashCode() => HashCode.Combine(Name, CatchPhrase, Bs);
    }
}
