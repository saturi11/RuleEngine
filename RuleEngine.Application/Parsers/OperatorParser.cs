using RuleEngine.Application.Exceptions;
using RuleEngine.Domain.Enums;

namespace RuleEngine.Application.Parsers;

public static class OperatorParser
{
    public static LogicalOperator ParseLogical(string op) => op.ToUpperInvariant() switch
    {
        "AND" => LogicalOperator.AND,
        "OR" => LogicalOperator.OR,
        "NOT" => LogicalOperator.NOT,
        _ => throw new RuleParsingException($"Unknown logical operator: '{op}'.")
    };

    public static ComparisonOperator ParseComparison(string op) => op switch
    {
        ">" => ComparisonOperator.GreaterThan,
        "<" => ComparisonOperator.LessThan,
        ">=" => ComparisonOperator.GreaterThanOrEqual,
        "<=" => ComparisonOperator.LessThanOrEqual,
        "==" => ComparisonOperator.Equal,
        "!=" => ComparisonOperator.NotEqual,
        _ => throw new RuleParsingException($"Unknown comparison operator: '{op}'.")
    };
}