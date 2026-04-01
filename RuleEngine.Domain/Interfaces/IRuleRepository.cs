using RuleEngine.Domain.Entities;

namespace RuleEngine.Domain.Interfaces;

public interface IRuleRepository
{
    Task<Rule?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Rule>> GetAllAsync(CancellationToken ct = default);
    Task AddAsync(Rule rule, CancellationToken ct = default);
}