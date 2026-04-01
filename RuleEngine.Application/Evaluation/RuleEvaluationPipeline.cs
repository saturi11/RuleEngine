using System.Threading.Channels;
using RuleEngine.Application.Cache;
using RuleEngine.Domain.ValueObjects;

namespace RuleEngine.Application.Evaluation;

public sealed record EvaluationRequest(
    Guid RuleId,
    EvaluationContext Context,
    TaskCompletionSource<bool> Result);

public sealed class RuleEvaluationPipeline : IAsyncDisposable
{
    private readonly Channel<EvaluationRequest> _channel;
    private readonly CachedRuleEvaluator _evaluator;
    private readonly Task _worker;
    private readonly CancellationTokenSource _cts = new();

    public RuleEvaluationPipeline(CachedRuleEvaluator evaluator, int capacity = 1024)
    {
        _evaluator = evaluator;
        _channel = Channel.CreateBounded<EvaluationRequest>(new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = false,
            SingleWriter = false,
            AllowSynchronousContinuations = false
        });
        _worker = Task.Run(ProcessAsync);
    }

    public async Task<bool> EvaluateAsync(
        Guid ruleId,
        EvaluationContext context,
        CancellationToken ct = default)
    {
        var tcs = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var request = new EvaluationRequest(ruleId, context, tcs);
        await _channel.Writer.WriteAsync(request, ct);
        return await tcs.Task.WaitAsync(ct);
    }

    private async Task ProcessAsync()
    {
        await Parallel.ForEachAsync(
            _channel.Reader.ReadAllAsync(_cts.Token),
            new ParallelOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount,
                CancellationToken = _cts.Token
            },
            async (req, ct) =>
            {
                try
                {
                    var result = await _evaluator.EvaluateAsync(req.RuleId, req.Context, ct);
                    req.Result.TrySetResult(result);
                }
                catch (Exception ex)
                {
                    req.Result.TrySetException(ex);
                }
            });
    }

    public async ValueTask DisposeAsync()
    {
        _channel.Writer.Complete();
        await _cts.CancelAsync();
        await _worker;
        _cts.Dispose();
    }
}