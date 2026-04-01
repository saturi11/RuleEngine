using System.Text.Json;
using System.Text.Json.Serialization;

namespace RuleEngine.Application.DTOs;

public sealed class ConditionDto
{
    [JsonPropertyName("operator")]
    public string Operator { get; init; } = string.Empty;

    [JsonPropertyName("rules")]
    public List<ConditionDto>? Rules { get; init; }

    [JsonPropertyName("field")]
    public string? Field { get; init; }

    [JsonPropertyName("value")]
    public JsonElement Value { get; init; }
}