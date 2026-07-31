using MediatR;
using Seguradora.Application.Common.Interfaces;
using Seguradora.Domain.Policies;

namespace Seguradora.Application.Policies.Commands.CancelPolicy;

public sealed class CancelPolicyCommandHandler : IRequestHandler<CancelPolicyCommand>
{
    private readonly IPolicyRepository _policyRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelPolicyCommandHandler(IPolicyRepository policyRepository, IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelPolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await _policyRepository.GetByIdAsync(request.PolicyId, cancellationToken)
            ?? throw new InvalidOperationException($"Policy {request.PolicyId} not found.");

        policy.Cancel();
        _policyRepository.Update(policy);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
