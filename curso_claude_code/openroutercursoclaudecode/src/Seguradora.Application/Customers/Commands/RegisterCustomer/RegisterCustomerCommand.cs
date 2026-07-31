using MediatR;

namespace Seguradora.Application.Customers.Commands.RegisterCustomer;

public sealed record RegisterCustomerCommand(
    string Name,
    string Document,
    string Email,
    DateTime BirthDate) : IRequest<Guid>;
