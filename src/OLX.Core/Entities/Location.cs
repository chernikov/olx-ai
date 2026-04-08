namespace OLX.Core.Entities;

public class Location
{
    public int Id { get; set; }
    public string City { get; set; } = string.Empty;
    public string? Region { get; set; }
    public string Country { get; set; } = "Ukraine";

    public ICollection<Listing> Listings { get; set; } = new List<Listing>();
}
