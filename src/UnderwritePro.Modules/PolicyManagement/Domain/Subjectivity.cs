using UnderwritePro.SharedKernel.Base;

namespace UnderwritePro.Modules.PolicyManagement.Domain;

public class Subjectivity : BaseEntity
{
	public Guid SubmissionId { get; set; }
	public string Description { get; set; } = string.Empty; // e.g., "Medical report required"
	public DateTime DueDate { get; set; }
	public string Status { get; set; } = "Open";
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
	// Open, Met, Waived
}