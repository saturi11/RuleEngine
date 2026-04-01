using RuleEngine.Domain.Entities;
using RuleEngine.Domain.ValueObjects;

namespace RuleEngine.Domain.Interfaces;

public interface IRuleEvaluator
{
    bool Evaluate(Rule rule, EvaluationContext context);
}