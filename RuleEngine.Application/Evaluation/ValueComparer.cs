using RuleEngine.Application.Exceptions;
using RuleEngine.Domain.Enums;

namespace RuleEngine.Application.Evaluation;

public static class ValueComparer
{
    public static bool Compare(object contextValue, ComparisonOperator op, object ruleValue)
    {
        if (op is ComparisonOperator.Equal) return AreEqual(contextValue, ruleValue);
        if (op is ComparisonOperator.NotEqual) return !AreEqual(contextValue, ruleValue);

        if (TryToDouble(contextValue, out var left) && TryToDouble(ruleValue, out var right))
        {
            return op switch
            {
                ComparisonOperator.GreaterThan => left > right,
                ComparisonOperator.LessThan => left < right,
                ComparisonOperator.GreaterThanOrEqual => left >= right,
                ComparisonOperator.LessThanOrEqual => left <= right,
                _ => throw new RuleParsingException($"Unhandled operator: {op}.")
            };
        }

        throw new InvalidOperationException(
            $"Cannot apply '{op}' to '{contextValue.GetType().Name}' and '{ruleValue.GetType().Name}'.");
    }

    private static bool AreEqual(object a, object b)
    {
        if (a.GetType() == b.GetType()) return a.Equals(b);
        if (TryToDouble(a, out var da) && TryToDouble(b, out var db)) return da == db;
        return string.Equals(a.ToString(), b.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryToDouble(object value, out double result)
    {
        result = value switch
        {
            double d => d,
            float f => f,
            long l => l,
            int i => i,
            short s => s,
            byte b => b,
            decimal m => (double)m,
            _ => double.NaN
        };
        return !double.IsNaN(result) || value is double;
    }
}