using System.Text.Json;
using RuleEngine.Application.DTOs;
using RuleEngine.Application.Exceptions;
using RuleEngine.Domain.Entities;

namespace RuleEngine.Application.Parsers;

public sealed class RuleParser
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public Rule Parse(string json)
    {
        RuleDto dto;
        try
        {
            dto = JsonSerializer.Deserialize<RuleDto>(json, _jsonOptions)
                  ?? throw new RuleParsingException("Deserialized rule is null.");
        }
        catch (JsonException ex)
        {
            throw new RuleParsingException("Invalid JSON format.", ex);
        }

        return Parse(dto);
    }

    public Rule Parse(RuleDto dto)
    {
        Validate(dto);
        var condition = ConditionParser.Parse(dto.Condition);
        var action = ParseAction(dto.Action);
        return new Rule(Guid.NewGuid(), dto.Name, condition, action);
    }

    private static void Validate(RuleDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new RuleParsingException("Rule 'name' is required.");
        if (dto.Condition is null)
            throw new RuleParsingException("Rule 'condition' is required.");
        if (dto.Action is null)
            throw new RuleParsingException("Rule 'action' is required.");
    }

    private static RuleAction ParseAction(ActionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Type))
            throw new RuleParsingException("Action 'type' is required.");

        var value = dto.Value.ValueKind switch
        {
            JsonValueKind.True => (object)true,
            JsonValueKind.False => false,
            JsonValueKind.String => dto.Value.GetString()!,
            JsonValueKind.Number => dto.Value.TryGetInt64(out var l) ? l : dto.Value.GetDouble(),
            _ => throw new RuleParsingException($"Unsupported action value kind: {dto.Value.ValueKind}.")
        };

        return new RuleAction(dto.Type, value);
    }
}