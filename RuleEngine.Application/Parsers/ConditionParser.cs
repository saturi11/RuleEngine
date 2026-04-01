using System.Text.Json;
using RuleEngine.Application.DTOs;
using RuleEngine.Application.Exceptions;
using RuleEngine.Domain.Entities;
using RuleEngine.Domain.ValueObjects;

namespace RuleEngine.Application.Parsers;

public static class ConditionParser
{
    public static RuleCondition Parse(ConditionDto dto)
    {
        if (!string.IsNullOrWhiteSpace(dto.Field))
            return ParseLeaf(dto);

        if (dto.Rules is { Count: > 0 })
            return ParseComposite(dto);

        throw new RuleParsingException("Condition must have either 'field' (leaf) or 'rules' (composite).");
    }

    private static LeafCondition ParseLeaf(ConditionDto dto)
    {
        var field = new FieldPath(dto.Field!);
        var op = OperatorParser.ParseComparison(dto.Operator);
        var value = ResolveValue(dto.Value);
        return new LeafCondition(field, op, value);
    }

    private static CompositeCondition ParseComposite(ConditionDto dto)
    {
        var logicalOp = OperatorParser.ParseLogical(dto.Operator);
        var children = dto.Rules!.Select(Parse).ToList();
        return new CompositeCondition(logicalOp, children);
    }

    private static object ResolveValue(JsonElement element) => element.ValueKind switch
    {
        JsonValueKind.True => true,
        JsonValueKind.False => false,
        JsonValueKind.String => element.GetString()!,
        JsonValueKind.Number => element.TryGetInt64(out var l) ? l : element.GetDouble(),
        JsonValueKind.Null => throw new RuleParsingException("Null is not a valid rule value."),
        _ => throw new RuleParsingException($"Unsupported value kind: {element.ValueKind}.")
    };
}