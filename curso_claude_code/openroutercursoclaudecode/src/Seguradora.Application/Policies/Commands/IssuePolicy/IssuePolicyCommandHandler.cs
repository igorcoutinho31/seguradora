using MediatR;
using Seguradora.Application.Common.Interfaces;
using Seguradora.Domain.Common;
using Seguradora.Domain.Customers;
using Seguradora.Domain.Policies;
using Seguradora.Domain.Policies.Factories;
using Seguradora.Domain.Policies.Strategies;

namespace Seguradora.Application.Policies.Commands.IssuePolicy;

public sealed class IssuePolicyCommandHandler : IRequestHandler<IssuePolicyCommand, IssuePolicyResult>
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IPolicyRepository _policyRepository;
    private readonly PolicyFactoryProvider _policyFactoryProvider;
    private readonly PremiumCalculator _premiumCalculator;
    private readonly IUnitOfWork _unitOfWork;

    public IssuePolicyCommandHandler(
        ICustomerRepository customerRepository,
        IPolicyRepository policyRepository,
        PolicyFactoryProvider policyFactoryProvider,
        PremiumCalculator premiumCalculator,
        IUnitOfWork unitOfWork)
    {
        _customerRepository = customerRepository;
        _policyRepository = policyRepository;
        _policyFactoryProvider = policyFactoryProvider;
        _premiumCalculator = premiumCalculator;
        _unitOfWork = unitOfWork;
    }

    public async Task<IssuePolicyResult> Handle(IssuePolicyCommand request, CancellationToken cancellationToken)
    {
        var customer = await _customerRepository.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException($"Customer {request.CustomerId} not found.");

        var insuredAmount = new Money(request.InsuredAmount, request.Currency);

        var premiumInput = new PremiumCalculationInput(
            insuredAmount,
            customer.Age(DateTime.UtcNow),
            customer.RiskScore(),
            Array.Empty<Coverage>());

        var premium = _premiumCalculator.Calculate(request.Type, premiumInput);

        var factory = _policyFactoryProvider.GetFactory(request.Type);
        var policyNumber = $"{request.Type.ToString().ToUpperInvariant()}-{DateTime.UtcNow:yyyyMMddHHmmss}-{Guid.NewGuid().ToString()[..6]}";

        var policy = factory.Create(customer.Id, policyNumber, insuredAmount, premium, DateTime.UtcNow.Date);
        policy.Issue();

        await _policyRepository.AddAsync(policy, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new IssuePolicyResult(policy.Id, policy.PolicyNumber, policy.Premium.Amount, policy.Premium.Currency, policy.Status.ToString());
    }
}
