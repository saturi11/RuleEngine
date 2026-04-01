using System.Text.Json.Serialization;

namespace RuleEngine.Application.DTOs;

public sealed class RuleDto
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("condition")]
    public ConditionDto Condition { get; init; } = default!;

    [JsonPropertyName("action")]
    public ActionDto Action { get; init; } = default!;
}