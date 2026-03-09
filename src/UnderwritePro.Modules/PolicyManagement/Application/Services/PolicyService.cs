using Microsoft.EntityFrameworkCore;
using UnderwritePro.Modules.PolicyManagement.Application.Interfaces;
using UnderwritePro.Modules.PolicyManagement.Domain;

using UnderwritePro.Modules.PolicyManagement.Infrastructure;
using UnderwritePro.SharedKernel.Base;

namespace UnderwritePro.Modules.PolicyManagement.Application.Services;

public class PolicyService : IPolicyService
{
	private readonly PolicyDbContext _context;

	public PolicyService(PolicyDbContext context)
	{
		_context = context;
	}

	// Module 2.7: Underwriting Decision
	public async Task<Result> RecordDecisionAsync(Guid submissionId, string decision, string reason, Guid underwriterId)
	{
		var uwDecision = new UWDecision
		{
			
			SubmissionId = submissionId,
			Decision = decision,
			Reason = reason,
			DecidedBy = underwriterId,
			DecidedDate = DateTime.UtcNow,
			CreatedAt = DateTime.UtcNow
		};

		_context.UWDecisions.Add(uwDecision);
		await _context.SaveChangesAsync();
		return Result.Success();
	}

	// Module 2.7: Adding Subjectivities
	public async Task<Result> AddSubjectivityAsync(Guid submissionId, string description, DateTime dueDate)
	{
		var sub = new Subjectivity
		{
			SubmissionId = submissionId,
			 
			Description = description,
			DueDate = dueDate,
			Status = "Open",
			CreatedAt = DateTime.UtcNow
		};

		_context.Subjectivities.Add(sub);
		await _context.SaveChangesAsync();
		return Result.Success();
	}

	// Module 2.8: Binding the Policy
	public async Task<Result<string>> BindPolicyAsync(Guid quoteId)
	{
		var quote = await _context.Quotes.FindAsync(quoteId);
		if (quote == null) return Result<string>.Failure("Quote not found.");

		// Create the Policy record
		var policy = new Policy
		{
			//Id = Guid.NewGuid(),
			SubmissionId = quote.SubmissionId,
			PolicyNumber = $"POL-{DateTime.Now.Year}-{new Random().Next(1000, 9999)}",
			InceptionDate = DateTime.UtcNow,
			ExpiryDate = DateTime.UtcNow.AddYears(1),
			Status = "Active",
			ProductLine = "General Insurance",
			CoverageJSON = "{}", // To be filled later
			CreatedAt = DateTime.UtcNow
		};

		_context.Policies.Add(policy);
		quote.Status = "Bound"; // Update quote status

		await _context.SaveChangesAsync();

		return Result<string>.Success(policy.PolicyNumber);
	}
}