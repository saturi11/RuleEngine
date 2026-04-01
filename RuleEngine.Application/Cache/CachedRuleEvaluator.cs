using RuleEngine.Application.Evaluation;
using RuleEngine.Domain.Entities;
using RuleEngine.Domain.Interfaces;
using RuleEngine.Domain.ValueObjects;

namespace RuleEngine.Application.Cache;

public sealed class CachedRuleEvaluator
{
    private readonly CompiledRuleCache _cache;
    private readonly IRuleRepository _repository;
    private readonly IRuleEvaluator _evaluator;

    public CachedRuleEvaluator(
        CompiledRuleCache cache,
        IRuleRepository repository,
        IRuleEvaluator evaluator)
    {
        _cache = cache;
        _repository = repository;
        _evaluator = evaluator;
    }

    public async Task<bool> EvaluateAsync(
        Guid ruleId,
        EvaluationContext context,
        CancellationToken ct = default)
    {
        var rule = await ResolveAsync(ruleId, ct);
        return _evaluator.Evaluate(rule, context);
    }

    public async Task<IReadOnlyList<RuleAction>> EvaluateManyAsync(
        IEnumerable<Guid> ruleIds,
        EvaluationContext context,
        CancellationToken ct = default)
    {
        var results = new List<RuleAction>();

        await Parallel.ForEachAsync(
            ruleIds,
            new ParallelOptions { CancellationToken = ct },
            async (id, token) =>
            {
                var rule = await ResolveAsync(id, token);
                if (_evaluator.Evaluate(rule, context))
                    lock (results) results.Add(rule.Action);
            });

        return results;
    }

    private async Task<Rule> ResolveAsync(Guid ruleId, CancellationToken ct)
    {
        if (_cache.TryGet(ruleId, out var cached) && cached is not null)
            return cached;

        var sem = _cache.GetLock(ruleId);
        await sem.WaitAsync(ct);
        try
        {
            if (_cache.TryGet(ruleId, out cached) && cached is not null)
                return cached;

            var rule = await _repository.GetByIdAsync(ruleId, ct)
                       ?? throw new InvalidOperationException($"Rule '{ruleId}' not found.");

            _cache.Set(rule);
            return rule;
        }
        finally
        {
            sem.Release();
        }
    }
}