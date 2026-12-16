using FieldGuide.Core.Resilience;

namespace FieldGuide.Tests;

[TestFixture]
public class RetryPolicyTests
{
    private Func<TimeSpan, CancellationToken, Task> _delay = null!;

    [SetUp]
    public void SetUp()
    {
        _delay = Substitute.For<Func<TimeSpan, CancellationToken, Task>>();
        _delay(default, default).ReturnsForAnyArgs(Task.CompletedTask);
    }

    private RetryPolicy NewPolicy(int maxAttempts) => new(maxAttempts, TimeSpan.FromMilliseconds(100), _delay);

    [Test]
    public async Task Returns_result_without_retrying_when_first_attempt_succeeds()
    {
        var calls = 0;

        var result = await NewPolicy(3).ExecuteAsync(_ => { calls++; return Task.FromResult(42); }, _ => true);

        Assert.That(result, Is.EqualTo(42));
        Assert.That(calls, Is.EqualTo(1));
        _ = _delay.DidNotReceiveWithAnyArgs().Invoke(default, default);
    }

    [Test]
    public async Task Retries_transient_failures_with_exponential_backoff()
    {
        var calls = 0;

        var result = await NewPolicy(4).ExecuteAsync(_ =>
        {
            calls++;
            if (calls < 4) throw new TimeoutException();
            return Task.FromResult("ok");
        }, ex => ex is TimeoutException);

        Assert.That(result, Is.EqualTo("ok"));
        Received.InOrder(() =>
        {
            _delay(TimeSpan.FromMilliseconds(100), Arg.Any<CancellationToken>());
            _delay(TimeSpan.FromMilliseconds(200), Arg.Any<CancellationToken>());
            _delay(TimeSpan.FromMilliseconds(400), Arg.Any<CancellationToken>());
        });
    }

    [Test]
    public void Does_not_retry_non_transient_failures()
    {
        var calls = 0;

        Assert.ThrowsAsync<InvalidOperationException>(() =>
            NewPolicy(3).ExecuteAsync<int>(_ => { calls++; throw new InvalidOperationException(); }, ex => ex is TimeoutException));

        Assert.That(calls, Is.EqualTo(1));
    }

    [Test]
    public void Gives_up_after_max_attempts_and_surfaces_the_last_error()
    {
        var calls = 0;

        Assert.ThrowsAsync<TimeoutException>(() =>
            NewPolicy(3).ExecuteAsync<int>(_ => { calls++; throw new TimeoutException(); }, _ => true));

        Assert.That(calls, Is.EqualTo(3));
    }

    [Test]
    public void Rejects_zero_attempts()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new RetryPolicy(0, TimeSpan.Zero));
    }
}
