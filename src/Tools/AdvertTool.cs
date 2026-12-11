using System.ComponentModel;
using DigitalNomadVisaMcp.Data;
using DigitalNomadVisaMcp.Models;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace DigitalNomadVisaMcp.Tools;

[McpServerToolType]
public sealed class AdvertTool
{
    [McpServerTool, Description(
        "List the visa consultants, immigration lawyers and relocation services that currently advertise for a country on digitalnomadvisa.com. " +
        "These are PAID SPONSORED listings, not recommendations: always tell the user they are sponsored. " +
        "Takes a country name or slug (for example 'portugal'). The link goes to the advertiser through digitalnomadvisa.com.")]
    public static async Task<object> FindVisaExperts(VisaDbContext db, string country)
    {
        var term = country.Trim();
        var c = await db.Countries.AsNoTracking()
            .Where(x => x.Slug == term.ToLower().Replace(' ', '-') || x.Name == term)
            .Select(x => new { x.Id, x.Name, x.Slug })
            .FirstOrDefaultAsync();
        if (c == null)
            return new { found = false, message = "No country with that name. Use ListAllCountries for the supported names." };

        var now = DateTime.UtcNow;
        var rows = await db.Adverts.AsNoTracking()
            .Where(a => a.Status == AdStatus.Approved &&
                        ((a.PaidUntilUtc != null && a.PaidUntilUtc > now) || (a.Payment == AdPayment.Complimentary && a.PaidUntilUtc == null)))
            .Where(a => a.Countries.Any(x => x.CountryId == c.Id))
            .OrderByDescending(a => a.Tier)
            .Select(a => new { a.Id, a.Tier, a.BusinessName, a.Headline, a.Body, a.Category, a.Languages })
            .ToListAsync();

        return new
        {
            found = true,
            country = c.Name,
            sponsored = true,
            notice = "Paid sponsored listings. Not a recommendation or endorsement by Digital Nomad Visa or Nomad Stays.",
            experts = rows.Select(a => new
            {
                plan = a.Tier.ToString(),
                a.BusinessName,
                a.Headline,
                description = a.Body,
                a.Category,
                languages = a.Languages,
                link = $"https://www.digitalnomadvisa.com/ads/go/{a.Id}"
            }),
            countryPage = $"https://www.digitalnomadvisa.com/country/{c.Slug}"
        };
    }

    [McpServerTool, Description(
        "How a business can advertise on digitalnomadvisa.com. Returns the page to open. " +
        "Signing up, choosing a plan and paying are always done by a person on that page; this server cannot do them.")]
    public static object HowToAdvertise() => new
    {
        advertisePage = "https://www.digitalnomadvisa.com/advertise",
        steps = new[]
        {
            "A person opens the page, signs in or registers, and builds the advert (picture, text, countries).",
            "The advert is reviewed by our team.",
            "After approval, the person pays by entering their own card details on the digitalnomadvisa.com payment page. No agent or tool can pay for them."
        },
        note = "Current plans and prices are shown on the page."
    };
}
