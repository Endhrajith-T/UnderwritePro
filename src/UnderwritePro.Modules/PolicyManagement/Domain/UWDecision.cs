using UnderwritePro.SharedKernel.Base;

namespace UnderwritePro.Modules.PolicyManagement.Domain;

public class UWDecision : BaseEntity
{
	public Guid SubmissionId { get; set; }
	public string Decision { get; set; } = string.Empty; // Approve, Decline, Refer
	public string Reason { get; set; } = string.Empty; // Why this decision was made
	public Guid DecidedBy { get; set; } // The UserID of the Underwriter
	public DateTime DecidedDate { get; set; } = DateTime.UtcNow;

	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}