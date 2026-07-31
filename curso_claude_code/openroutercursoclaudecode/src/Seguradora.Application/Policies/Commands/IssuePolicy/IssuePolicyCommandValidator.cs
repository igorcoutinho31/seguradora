using FluentValidation;

namespace Seguradora.Application.Policies.Commands.IssuePolicy;

public sealed class IssuePolicyCommandValidator : AbstractValidator<IssuePolicyCommand>
{
    public IssuePolicyCommandValidator()
    {
        RuleFor(c => c.CustomerId).NotEmpty();
        RuleFor(c => c.InsuredAmount).GreaterThan(0);
        RuleFor(c => c.Currency).NotEmpty().Length(3);
    }
}
