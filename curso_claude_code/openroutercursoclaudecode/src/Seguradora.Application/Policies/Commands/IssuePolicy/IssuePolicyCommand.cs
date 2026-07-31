using MediatR;
using Seguradora.Domain.Policies;

namespace Seguradora.Application.Policies.Commands.IssuePolicy;

public sealed record IssuePolicyCommand(
    Guid CustomerId,
    InsuranceType Type,
    decimal InsuredAmount,
    string Currency) : IRequest<IssuePolicyResult>;

public sealed record IssuePolicyResult(Guid PolicyId, string PolicyNumber, decimal Premium, string Currency, string Status);
