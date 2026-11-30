using MediatR;

namespace Seguradora.Application.Policies.Queries.GetPolicyById;

public sealed record GetPolicyByIdQuery(Guid PolicyId) : IRequest<PolicyDto?>;

public sealed record PolicyDto(
    Guid Id,
    string PolicyNumber,
    Guid CustomerId,
    string Type,
    decimal Premium,
    string Currency,
    string Status,
    DateTime StartDate,
    DateTime EndDate,
    IReadOnlyCollection<string> Coverages);
