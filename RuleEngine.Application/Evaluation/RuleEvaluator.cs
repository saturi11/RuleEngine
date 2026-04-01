using RuleEngine.Domain.Entities;
using RuleEngine.Domain.Interfaces;
using RuleEngine.Domain.ValueObjects;

namespace RuleEngine.Application.Evaluation;

public sealed class RuleEvaluator : IRuleEvaluator
{
    public bool Evaluate(Rule rule, EvaluationContext context)
        => ConditionEvaluator.Evaluate(rule.Condition, context);
}