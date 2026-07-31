using MediatR;

namespace Seguradora.Application.Claims.Commands.FileClaim;

public sealed record FileClaimCommand(
    Guid PolicyId,
    string Description,
    DateTime IncidentDate,
    decimal Amount) : IRequest<Guid>;
