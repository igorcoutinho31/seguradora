using MediatR;

namespace Seguradora.Application.Policies.Commands.CancelPolicy;

public sealed record CancelPolicyCommand(Guid PolicyId) : IRequest;
