using RuleEngine.Application.Exceptions;
using RuleEngine.Domain.Entities;
using RuleEngine.Domain.Enums;
using RuleEngine.Domain.ValueObjects;

namespace RuleEngine.Application.Evaluation;

public static class ConditionEvaluator
{
    public static bool Evaluate(RuleCondition condition, EvaluationContext context)
        => condition switch
        {
            LeafCondition leaf => EvaluateLeaf(leaf, context),
            CompositeCondition composite => EvaluateComposite(composite, context),
            _ => throw new RuleParsingException($"Unknown condition type: {condition.GetType().Name}.")
        };

    private static bool EvaluateLeaf(LeafCondition leaf, EvaluationContext context)
    {
        if (!context.TryGetValue(leaf.Field, out var value) || value is null)
            throw new InvalidOperationException($"Field '{leaf.Field}' not found in context.");

        return ValueComparer.Compare(value, leaf.Operator, leaf.Value);
    }

    private static bool EvaluateComposite(CompositeCondition composite, EvaluationContext context)
        => composite.Operator switch
        {
            LogicalOperator.AND => EvaluateAnd(composite.Rules, context),
            LogicalOperator.OR => EvaluateOr(composite.Rules, context),
            LogicalOperator.NOT => !Evaluate(composite.Rules[0], context),
            _ => throw new RuleParsingException($"Unknown logical operator: {composite.Operator}.")
        };

    private static bool EvaluateAnd(IReadOnlyList<RuleCondition> rules, EvaluationContext context)
    {
        foreach (var rule in rules)
            if (!Evaluate(rule, context)) return false;
        return true;
    }

    private static bool EvaluateOr(IReadOnlyList<RuleCondition> rules, EvaluationContext context)
    {
        foreach (var rule in rules)
            if (Evaluate(rule, context)) return true;
        return false;
    }
}