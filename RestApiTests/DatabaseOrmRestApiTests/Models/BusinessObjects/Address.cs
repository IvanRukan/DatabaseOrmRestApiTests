namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects
{
    public class Address
    {
        public required string Street { get; set; }
        public required string Suite { get; set; }
        public required string City { get; set; }
        public required string Zipcode { get; set; }
        public required Geo Geo { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not Address other)
            {
                return false;
            }
            return Street == other.Street &&
                   Suite == other.Suite &&
                   City == other.City &&
                   Zipcode == other.Zipcode &&
                   Equals(Geo, other.Geo);
        }

        public override int GetHashCode() => HashCode.Combine(Street, Suite, City, Zipcode, Geo);
    }
}
