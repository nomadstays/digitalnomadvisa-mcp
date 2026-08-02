namespace DigitalNomadVisaMcp.Models;

public class DigitalNomadVisa
{
    public int Id { get; set; }
    public string Country { get; set; } = string.Empty;
    public string CountrySlug { get; set; } = string.Empty;
    public string VisaName { get; set; } = string.Empty;
    public int DurationMonths { get; set; }
    public decimal IncomeRequirement { get; set; }
    public string IncomeRequirementPeriod { get; set; } = "monthly";
    public string TaxInfo { get; set; } = string.Empty;
    public int ProcessingTimeDays { get; set; }
    public string ApplicationLink { get; set; } = string.Empty;
    public string Pros { get; set; } = string.Empty;
    public string Cons { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; }

    public List<VisaFAQ> FAQs { get; set; } = new();
}
