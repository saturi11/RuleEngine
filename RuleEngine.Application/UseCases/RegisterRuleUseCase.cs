using RuleEngine.Application.DTOs;
using RuleEngine.Application.Parsers;
using RuleEngine.Domain.Interfaces;
using System.Diagnostics.Metrics;

namespace RuleEngine.Application.UseCases;

public sealed class RegisterRuleUseCase
{
    private readonly RuleParser _parser;
    private readonly IRuleRepository _repository;
    private readonly IRuleCache _cache;

    public RegisterRuleUseCase(RuleParser parser, IRuleRepository repository, IRuleCache cache)
    {
        _parser = parser;
        _repository = repository;
        _cache = cache;
    }

    public async Task<Guid> ExecuteAsync(RuleDto dto, CancellationToken ct = default)
    {
        var rule = _parser.Parse(dto);
        await _repository.AddAsync(rule, ct);
        _cache.Set(rule);
        return rule.Id;
    }
}