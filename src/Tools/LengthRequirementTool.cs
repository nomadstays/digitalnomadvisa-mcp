using System.ComponentModel;
using DigitalNomadVisaMcp.Data;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace DigitalNomadVisaMcp.Tools;

[McpServerToolType]
public sealed class LengthRequirementTool
{
    [McpServerTool, Description("Find digital nomad visas that allow a stay of at least the given number of months.")]
    public static async Task<object> SearchByMinLength(VisaDbContext db, int minMonths)
    {
        return await db.DigitalNomadVisas
            .Where(v => v.DurationMonths >= minMonths)
            .OrderByDescending(v => v.DurationMonths)
            .Select(v => new { v.Country, v.VisaName, v.DurationMonths, v.CountrySlug })
            .ToListAsync();
    }
}
