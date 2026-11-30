using MediatR;
using Microsoft.AspNetCore.Mvc;
using Seguradora.Application.Policies.Commands.CancelPolicy;
using Seguradora.Application.Policies.Commands.IssuePolicy;
using Seguradora.Application.Policies.Queries.GetPolicyById;

namespace Seguradora.Api.Controllers;

[ApiController]
[Route("api/policies")]
public sealed class PoliciesController : ControllerBase
{
    private readonly ISender _sender;

    public PoliciesController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(IssuePolicyResult), StatusCodes.Status201Created)]
    public async Task<IActionResult> Issue([FromBody] IssuePolicyCommand command, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = result.PolicyId }, result);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PolicyDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var policy = await _sender.Send(new GetPolicyByIdQuery(id), cancellationToken);
        return policy is null ? NotFound() : Ok(policy);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        await _sender.Send(new CancelPolicyCommand(id), cancellationToken);
        return NoContent();
    }
}
