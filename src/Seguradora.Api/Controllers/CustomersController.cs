using MediatR;
using Microsoft.AspNetCore.Mvc;
using Seguradora.Application.Customers.Commands.RegisterCustomer;

namespace Seguradora.Api.Controllers;

[ApiController]
[Route("api/customers")]
public sealed class CustomersController : ControllerBase
{
    private readonly ISender _sender;

    public CustomersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    public async Task<IActionResult> Register([FromBody] RegisterCustomerCommand command, CancellationToken cancellationToken)
    {
        var id = await _sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(Register), new { id }, id);
    }
}
