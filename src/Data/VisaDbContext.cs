using Microsoft.EntityFrameworkCore;
using DigitalNomadVisaMcp.Models;

namespace DigitalNomadVisaMcp.Data;

// Read-only view of the shared nomadvisa database — no Identity/admin tables.
// Owning schema (migrations, admin CRUD) lives in the private digitalnomadvisa repo.
public class VisaDbContext : DbContext
{
    public VisaDbContext(DbContextOptions<VisaDbContext> options) : base(options) { }

    public DbSet<DigitalNomadVisa> DigitalNomadVisas { get; set; } = null!;
    public DbSet<VisaFAQ> VisaFAQs { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<DigitalNomadVisa>().ToTable("DigitalNomadVisas", "dbo");
        modelBuilder.Entity<VisaFAQ>().ToTable("VisaFAQs", "dbo");

        modelBuilder.Entity<DigitalNomadVisa>()
            .Property(v => v.IncomeRequirement)
            .HasPrecision(18, 2);

        modelBuilder.Entity<DigitalNomadVisa>()
            .HasMany(v => v.FAQs)
            .WithOne(f => f.Visa)
            .HasForeignKey(f => f.VisaId);
    }
}
