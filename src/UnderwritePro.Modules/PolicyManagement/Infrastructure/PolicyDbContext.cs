using Microsoft.EntityFrameworkCore;
using UnderwritePro.Modules.PolicyManagement.Domain;
 

namespace UnderwritePro.Modules.PolicyManagement.Infrastructure;

public class PolicyDbContext : DbContext
{
	public PolicyDbContext(DbContextOptions<PolicyDbContext> options) : base(options) { }

	// Your 4 Core Tables
	public DbSet<Policy> Policies { get; set; }
	public DbSet<Quote> Quotes { get; set; }
	public DbSet<UWDecision> UWDecisions { get; set; }
	public DbSet<Subjectivity> Subjectivities { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		base.OnModelCreating(modelBuilder);
		 

		// This tells SQL Server to use 18 digits with 2 decimal places (e.g., 1000.50)
		modelBuilder.Entity<Quote>()
			.Property(p => p.BasePremium)
			.HasColumnType("decimal(18,2)");

		modelBuilder.Entity<Quote>()
			.Property(p => p.TotalPremium)
			.HasColumnType("decimal(18,2)");

		// Define Table Names for clarity
		modelBuilder.Entity<Policy>().ToTable("Policies");
		modelBuilder.Entity<Quote>().ToTable("Quotes");
		modelBuilder.Entity<UWDecision>().ToTable("UWDecisions");
		modelBuilder.Entity<Subjectivity>().ToTable("Subjectivities");

		// Example: Ensure PolicyNumber is unique
		modelBuilder.Entity<Policy>()
			.HasIndex(p => p.PolicyNumber)
			.IsUnique();
	}
}