using RuleEngine.Domain.Enums;
using RuleEngine.Domain.ValueObjects;

namespace RuleEngine.Domain.Entities;

public abstract class RuleCondition { }

public sealed class CompositeCondition : RuleCondition
{
    public LogicalOperator Operator { get; }
    public IReadOnlyList<RuleCondition> Rules { get; }

    public CompositeCondition(LogicalOperator op, IReadOnlyList<RuleCondition> rules)
    {
        if (op == LogicalOperator.NOT && rules.Count != 1)
            throw new ArgumentException("NOT operator requires exactly one rule.");

        Operator = op;
        Rules = rules ?? throw new ArgumentNullException(nameof(rules));
    }
}

public sealed class LeafCondition : RuleCondition
{
    public FieldPath Field { get; }
    public ComparisonOperator Operator { get; }
    public object Value { get; }

    public LeafCondition(FieldPath field, ComparisonOperator op, object value)
    {
        Field = field ?? throw new ArgumentNullException(nameof(field));
        Operator = op;
        Value = value ?? throw new ArgumentNullException(nameof(value));
    }
}