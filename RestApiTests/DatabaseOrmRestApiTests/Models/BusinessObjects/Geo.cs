namespace DatabaseOrmRestApiTests.DatabaseOrmRestApiTests.Models.BusinessObjects
{
    public class Geo
    {
        public required string Lat { get; set; }
        public required string Lng { get; set; }

        public override bool Equals(object obj)
        {
            if (obj is not Geo other)
            {
                return false;
            }
            return Lat == other.Lat && Lng == other.Lng;
        }

        public override int GetHashCode() => HashCode.Combine(Lat, Lng);
    }
}
