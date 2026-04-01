using System.Text.Json;
using System.Text.Json.Serialization;

namespace RuleEngine.Application.DTOs;

public sealed class ActionDto
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = string.Empty;

    [JsonPropertyName("value")]
    public JsonElement Value { get; init; }
}