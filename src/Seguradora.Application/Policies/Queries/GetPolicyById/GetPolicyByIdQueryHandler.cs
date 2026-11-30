using MediatR;
using Seguradora.Domain.Policies;

namespace Seguradora.Application.Policies.Queries.GetPolicyById;

public sealed class GetPolicyByIdQueryHandler : IRequestHandler<GetPolicyByIdQuery, PolicyDto?>
{
    private readonly IPolicyRepository _policyRepository;

    public GetPolicyByIdQueryHandler(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public async Task<PolicyDto?> Handle(GetPolicyByIdQuery request, CancellationToken cancellationToken)
    {
        var policy = await _policyRepository.GetByIdAsync(request.PolicyId, cancellationToken);
        if (policy is null) return null;

        return new PolicyDto(
            policy.Id,
            policy.PolicyNumber,
            policy.CustomerId,
            policy.Type.ToString(),
            policy.Premium.Amount,
            policy.Premium.Currency,
            policy.Status.ToString(),
            policy.StartDate,
            policy.EndDate,
            policy.Coverages.Select(c => c.Name).ToList());
    }
}
