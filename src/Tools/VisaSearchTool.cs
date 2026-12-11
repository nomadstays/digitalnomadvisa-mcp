using System.ComponentModel;
using DigitalNomadVisaMcp.Data;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace DigitalNomadVisaMcp.Tools;

[McpServerToolType]
public sealed class VisaSearchTool
{
    [McpServerTool, Description("Search digital nomad visas by country name (partial match).")]
    public static async Task<object> SearchByCountry(VisaDbContext db, string country)
    {
        var results = await db.DigitalNomadVisas
            .Where(v => EF.Functions.Like(v.Country, $"%{country}%"))
            .Select(v => new
            {
                v.Country,
                v.VisaName,
                v.DurationMonths,
                v.IncomeRequirement,
                v.IncomeRequirementPeriod,
                v.ProcessingTimeDays,
                v.ApplicationLink,
                v.CountrySlug
            })
            .ToListAsync();

        return results;
    }

    [McpServerTool, Description("Get full details for a digital nomad visa, including FAQs, by country slug.")]
    public static async Task<object?> GetVisaBySlug(VisaDbContext db, string countrySlug)
    {
        var visa = await db.DigitalNomadVisas
            .Include(v => v.FAQs)
            .FirstOrDefaultAsync(v => v.CountrySlug == countrySlug);

        if (visa == null) return null;

        var hero = await db.Countries.Where(c => c.Slug == countrySlug).Select(c => c.HeroImage).FirstOrDefaultAsync();
        var folder = System.Text.RegularExpressions.Regex.Replace(visa.Country.ToLowerInvariant(), @"\s", "");

        return new
        {
            CountryPageUrl = $"https://www.digitalnomadvisa.com/country/{visa.CountrySlug}",
            PhotoUrl = string.IsNullOrWhiteSpace(hero) ? null
                : $"https://images.nomadstays.com/nomadstays/img/locations/{folder}/{Uri.EscapeDataString(hero)}?width=1200",
            visa.Country,
            visa.VisaName,
            visa.DurationMonths,
            visa.IncomeRequirement,
            visa.IncomeRequirementPeriod,
            visa.TaxInfo,
            visa.ProcessingTimeDays,
            visa.ApplicationLink,
            visa.Pros,
            visa.Cons,
            visa.LastUpdated,
            FAQs = visa.FAQs.Select(f => new { f.Question, f.Answer })
        };
    }

    [McpServerTool, Description("List all countries that currently offer a digital nomad visa.")]
    public static async Task<object> ListAllCountries(VisaDbContext db)
    {
        return await db.DigitalNomadVisas
            .OrderBy(v => v.Country)
            .Select(v => new { v.Country, v.CountrySlug, v.VisaName })
            .ToListAsync();
    }
}
