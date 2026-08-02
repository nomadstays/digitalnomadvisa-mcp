using System.ComponentModel;
using DigitalNomadVisaMcp.Data;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol.Server;

namespace DigitalNomadVisaMcp.Tools;

[McpServerToolType]
public sealed class IncomeRequirementTool
{
    [McpServerTool, Description("Find digital nomad visas whose monthly income requirement is at or below the given amount (USD).")]
    public static async Task<object> SearchByMonthlyIncome(VisaDbContext db, double maxMonthlyIncome)
    {
        return await db.DigitalNomadVisas
            .Where(v => v.IncomeRequirementPeriod == "monthly" && (double)v.IncomeRequirement <= maxMonthlyIncome)
            .OrderBy(v => v.IncomeRequirement)
            .Select(v => new { v.Country, v.VisaName, v.IncomeRequirement, v.IncomeRequirementPeriod, v.CountrySlug })
            .ToListAsync();
    }

    [McpServerTool, Description("Find digital nomad visas whose annual income requirement is at or below the given amount (USD).")]
    public static async Task<object> SearchByAnnualIncome(VisaDbContext db, double maxAnnualIncome)
    {
        return await db.DigitalNomadVisas
            .Where(v => v.IncomeRequirementPeriod == "annual" && (double)v.IncomeRequirement <= maxAnnualIncome)
            .OrderBy(v => v.IncomeRequirement)
            .Select(v => new { v.Country, v.VisaName, v.IncomeRequirement, v.IncomeRequirementPeriod, v.CountrySlug })
            .ToListAsync();
    }
}
