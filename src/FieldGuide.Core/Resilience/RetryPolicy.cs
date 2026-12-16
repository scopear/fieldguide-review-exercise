namespace FieldGuide.Core.Resilience;

/// <summary>
/// Retries an async operation with exponential backoff when it fails with a transient error.
/// </summary>
public sealed class RetryPolicy
{
    private readonly int _maxAttempts;
    private readonly TimeSpan _baseDelay;
    private readonly Func<TimeSpan, CancellationToken, Task> _delay;

    /// <param name="maxAttempts">Total attempts, including the first. Must be at least 1.</param>
    /// <param name="baseDelay">Delay before the second attempt; doubles for each attempt after that.</param>
    /// <param name="delay">Delay function used between attempts. Defaults to <see cref="Task.Delay(TimeSpan, CancellationToken)"/>.</param>
    public RetryPolicy(int maxAttempts, TimeSpan baseDelay, Func<TimeSpan, CancellationToken, Task>? delay = null)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(maxAttempts, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(baseDelay, TimeSpan.Zero);

        _maxAttempts = maxAttempts;
        _baseDelay = baseDelay;
        _delay = delay ?? ((d, ct) => Task.Delay(d, ct));
    }

    public async Task<T> ExecuteAsync<T>(
        Func<CancellationToken, Task<T>> operation,
        Func<Exception, bool> isTransient,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);
        ArgumentNullException.ThrowIfNull(isTransient);

        for (var attempt = 1; ; attempt++)
        {
            try
            {
                return await operation(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception ex) when (attempt < _maxAttempts && isTransient(ex) && !cancellationToken.IsCancellationRequested)
            {
                await _delay(DelayFor(attempt), cancellationToken).ConfigureAwait(false);
            }
        }
    }

    internal TimeSpan DelayFor(int attempt) =>
        TimeSpan.FromTicks(_baseDelay.Ticks * (1L << (attempt - 1)));
}
