using FluentAssertions;
using Moq;
using Seguradora.Application.Common.Interfaces;
using Seguradora.Application.Policies.Commands.IssuePolicy;
using Seguradora.Domain.Customers;
using Seguradora.Domain.Policies;
using Seguradora.Domain.Policies.Factories;
using Seguradora.Domain.Policies.Strategies;
using Xunit;

namespace Seguradora.Application.Tests.Policies;

public class IssuePolicyCommandHandlerTests
{
    [Fact]
    public async Task Handle_ExistingCustomer_IssuesActivePolicyAndSaves()
    {
        var customer = new Customer("Maria Silva", new Document("52998224725"), "maria@example.com", new DateTime(1990, 1, 1));

        var customerRepository = new Mock<ICustomerRepository>();
        customerRepository.Setup(r => r.GetByIdAsync(customer.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(customer);

        var policyRepository = new Mock<IPolicyRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();

        var factoryProvider = new PolicyFactoryProvider(new IPolicyFactory[] { new AutoPolicyFactory() });
        var calculator = new PremiumCalculator(new IPremiumCalculationStrategy[] { new AutoPremiumStrategy() });

        var handler = new IssuePolicyCommandHandler(
            customerRepository.Object,
            policyRepository.Object,
            factoryProvider,
            calculator,
            unitOfWork.Object);

        var command = new IssuePolicyCommand(customer.Id, InsuranceType.Auto, 50_000m, "BRL");

        var result = await handler.Handle(command, CancellationToken.None);

        result.Status.Should().Be(nameof(PolicyStatus.Active));
        result.Premium.Should().BeGreaterThan(0);
        policyRepository.Verify(r => r.AddAsync(It.IsAny<Policy>(), It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownCustomer_Throws()
    {
        var customerRepository = new Mock<ICustomerRepository>();
        customerRepository.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        var handler = new IssuePolicyCommandHandler(
            customerRepository.Object,
            Mock.Of<IPolicyRepository>(),
            new PolicyFactoryProvider(new IPolicyFactory[] { new AutoPolicyFactory() }),
            new PremiumCalculator(new IPremiumCalculationStrategy[] { new AutoPremiumStrategy() }),
            Mock.Of<IUnitOfWork>());

        var command = new IssuePolicyCommand(Guid.NewGuid(), InsuranceType.Auto, 50_000m, "BRL");

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
    }
}
