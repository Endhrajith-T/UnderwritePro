using UnderwritePro.SharedKernel.Base;

namespace UnderwritePro.Modules.PolicyManagement.Domain;

public class Policy : BaseEntity
{
	public Guid SubmissionId { get; set; } // Links to the initial request
	public string PolicyNumber { get; set; } = string.Empty; // e.g., "POL-2026-001"
	public string ProductLine { get; set; } = string.Empty; // Life, Health, PnC
	public DateTime InceptionDate { get; set; } // Start date
	public DateTime ExpiryDate { get; set; } // End date
	public string Status { get; set; } = "Active"; // Active, Cancelled, Expired
	public string CoverageJSON { get; set; } = "{}";

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	// Detailed coverage data
}