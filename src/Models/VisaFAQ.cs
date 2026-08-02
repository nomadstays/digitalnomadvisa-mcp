namespace DigitalNomadVisaMcp.Models;

public class VisaFAQ
{
    public int Id { get; set; }
    public int VisaId { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;

    public DigitalNomadVisa? Visa { get; set; }
}
