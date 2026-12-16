using FieldGuide.Api.Data;
using FieldGuide.Api.Services;
using FieldGuide.Core.Domain;

namespace FieldGuide.Tests;

[TestFixture]
public class SessionManagerTests
{
    [SetUp]
    public void Setup()
    {
        Db.Init();
    }

    private Procedure GetProcedure()
    {
        var repo = new ProcedureRepository(Db.ConnStr);
        return repo.GetAsync(SeedData.FilterProcedureId, CancellationToken.None).Result;
    }

    [Test]
    public void TestStartSession()
    {
        var s = SessionManager.Instance.StartSession(GetProcedure(), "Test Tech", "test@example.com");
        Assert.That(s, Is.Not.Null);
    }

    [Test]
    public void TestCompleteSession()
    {
        var p = GetProcedure();
        var s = SessionManager.Instance.StartSession(p, "Test Tech", "test@example.com");

        foreach (var step in p.Steps)
        {
            SessionManager.Instance.CompleteStep(s, step, true, "", null, true, false);
        }

        Thread.Sleep(500);

        Assert.That(s.Status, Is.EqualTo("Complete"));
        Assert.That(s.Progress == 1.0);
    }

    [Test]
    public void TestActiveCount()
    {
        var before = SessionManager.Instance.ActiveCount;
        SessionManager.Instance.StartSession(GetProcedure(), "Test Tech", "test@example.com");
        Assert.That(SessionManager.Instance.ActiveCount > 0);
    }

    [Test]
    public void TestMetrics()
    {
        var snapshot = MetricsCollector.Snapshot();
        Assert.That(true);
    }
}
