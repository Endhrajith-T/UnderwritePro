using Microsoft.AspNetCore.Mvc;
using UnderwritePro.Modules.PolicyManagement.Application.Interfaces;

namespace UnderwritePro.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolicyController : ControllerBase
{
	private readonly IPolicyService _policyService;

	public PolicyController(IPolicyService policyService)
	{
		_policyService = policyService;
	}

	// Module 2.7: Record an Underwriter's Decision
	// Uses JSON Body via RecordDecisionRequest
	[HttpPost("decision")]
	public async Task<IActionResult> RecordDecision([FromBody] RecordDecisionRequest request)
	{
		// We extract the values from the 'request' object
		var result = await _policyService.RecordDecisionAsync(
			request.SubmissionId,
			request.Decision,
			request.Reason,
			Guid.Empty);

		return result.IsSuccess ? Ok(result) : BadRequest(result.Error);
	}

	// Module 2.7: Add a Condition (Subjectivity)
	// Uses JSON Body via AddSubjectivityRequest
	[HttpPost("subjectivity")]
	public async Task<IActionResult> AddSubjectivity([FromBody] AddSubjectivityRequest request)
	{
		var result = await _policyService.AddSubjectivityAsync(
			request.SubmissionId,
			request.Description,
			request.DueDate);

		return result.IsSuccess ? Ok(result) : BadRequest(result.Error);
	}

	// Module 2.8: Bind the Policy (Convert Quote to Policy)
	// Uses Path Variable {quoteId} from the URL
	[HttpPost("bind/{quoteId}")]
	public async Task<IActionResult> Bind(Guid quoteId)
	{
		var result = await _policyService.BindPolicyAsync(quoteId);
		return result.IsSuccess ? Ok(result) : BadRequest(result.Error);
	}
}

// Data Transfer Objects (DTOs) for JSON Request Bodies
public record RecordDecisionRequest(Guid SubmissionId, string Decision, string Reason);
public record AddSubjectivityRequest(Guid SubmissionId, string Description, DateTime DueDate);