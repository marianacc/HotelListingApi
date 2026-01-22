namespace HotelListingApi.Data
{
    public class Country
    {
        public int CountryId { get; set; }
        public required string Name { get; set; }
        public required string ShortName { get; set; }
        // to avoid null exceptions
        public IList<Hotel> Hotels { get; set; } = [];
    }
}
