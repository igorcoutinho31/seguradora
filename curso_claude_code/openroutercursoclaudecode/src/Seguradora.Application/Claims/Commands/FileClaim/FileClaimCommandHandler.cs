using MediatR;
using Seguradora.Application.Common.Interfaces;
using Seguradora.Domain.Claims;
using Seguradora.Domain.Common;
using Seguradora.Domain.Policies;

namespace Seguradora.Application.Claims.Commands.FileClaim;

public sealed class FileClaimCommandHandler : IRequestHandler<FileClaimCommand, Guid>
{
    private readonly IPolicyRepository _policyRepository;
    private readonly IClaimRepository _claimRepository;
    private readonly IUnitOfWork _unitOfWork;

    public FileClaimCommandHandler(IPolicyRepository policyRepository, IClaimRepository claimRepository, IUnitOfWork unitOfWork)
    {
        _policyRepository = policyRepository;
        _claimRepository = claimRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(FileClaimCommand request, CancellationToken cancellationToken)
    {
        var policy = await _policyRepository.GetByIdAsync(request.PolicyId, cancellationToken)
            ?? throw new InvalidOperationException($"Policy {request.PolicyId} not found.");

        if (!policy.IsActiveOn(request.IncidentDate))
            throw new InvalidOperationException("Policy is not active on the incident date.");

        var claimNumber = $"CLM-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..6]}";
        var claim = new Claim(policy.Id, claimNumber, request.Description, request.IncidentDate, new Money(request.Amount, policy.Premium.Currency));

        await _claimRepository.AddAsync(claim, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return claim.Id;
    }
}
