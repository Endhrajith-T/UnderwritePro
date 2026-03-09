using UnderwritePro.SharedKernel.Base;

namespace UnderwritePro.Modules.PolicyManagement.Domain;

public class Quote : BaseEntity
{
	public Guid SubmissionId { get; set; }
	public int VersionNo { get; set; }
	public decimal BasePremium { get; set; }
	public decimal TotalPremium { get; set; } // After loadings/discounts
	public string TermsJSON { get; set; } = "{}"; // Deductibles and Limits
	public DateTime ValidUntil { get; set; }
	public string Status { get; set; } = "Draft";
	public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}