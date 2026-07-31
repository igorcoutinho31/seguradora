using System.Linq.Expressions;

namespace Seguradora.Domain.Common;

public interface ISpecification<T>
{
    Expression<Func<T, bool>> ToExpression();
    bool IsSatisfiedBy(T candidate);
}
