using UnderwritePro.SharedKernel.Base;

namespace UnderwritePro.Modules.PolicyManagement.Application.Interfaces;

public interface IPolicyService
{
	// For Module 2.7: Underwriting Workflow
	Task<Result> RecordDecisionAsync(Guid submissionId, string decision, string reason, Guid underwriterId);
	Task<Result> AddSubjectivityAsync(Guid submissionId, string description, DateTime dueDate);

	// For Module 2.8: Policy Binding
	Task<Result<string>> BindPolicyAsync(Guid quoteId);
}