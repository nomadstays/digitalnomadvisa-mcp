namespace DigitalNomadVisaMcp.Models;

// Read-only subset of the advertising tables owned by the digitalnomadvisa site. Image bytes are never mapped here.
public enum AdTier { Bronze = 1, Silver = 2, Gold = 3 }
public enum AdStatus { Draft = 0, PendingReview = 1, Approved = 2, Rejected = 3, Paused = 4 }
public enum AdPayment { Unpaid = 0, Paid = 1, Complimentary = 2 }

public class Advert
{
    public int Id { get; set; }
    public AdTier Tier { get; set; }
    public AdStatus Status { get; set; }
    public AdPayment Payment { get; set; }
    public string BusinessName { get; set; } = string.Empty;
    public string Headline { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Languages { get; set; }
    public DateTime? PaidUntilUtc { get; set; }
    public List<AdvertCountry> Countries { get; set; } = new();
}

public class AdvertCountry
{
    public int AdvertId { get; set; }
    public int CountryId { get; set; }
}

public class Country
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? HeroImage { get; set; }
}
