using FieldGuide.Api.Data;
using FieldGuide.Core.Domain;
using FieldGuide.Core.Util;

namespace FieldGuide.Api.Services;

public class SessionManager
{
    private static SessionManager _instance;

    public static SessionManager Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (typeof(SessionManager))
                {
                    if (_instance == null)
                        _instance = new SessionManager();
                }
            }
            return _instance;
        }
    }

    private Dictionary<Guid, Session> _sessions = new Dictionary<Guid, Session>();
    private Timer _timer;

    public int ActiveCount;

    public event EventHandler<Session> SessionCompleted;

    private SessionManager()
    {
        SessionCompleted += NotificationService.Instance.OnSessionCompleted;
    }

    public void Start()
    {
        LoadFromDb();
        _timer = new Timer(_ => Sweep(), null, 0, 30000);
    }

    public Session StartSession(Procedure p, string name, string email)
    {
        var s = new Session
        {
            Id = Guid.NewGuid(),
            ProcedureId = p.Id,
            Procedure = p,
            TechnicianName = name,
            TechnicianEmail = email,
            StartedAt = DateTime.Now,
            Status = "active"
        };
        _sessions.Add(s.Id, s);
        ActiveCount++;
        Save(s);
        MetricsCollector.Record("session_started");
        return s;
    }

    public Session GetSession(Guid id)
    {
        if (_sessions.ContainsKey(id))
            return _sessions[id];
        return null;
    }

    public void CompleteStep(Session s, Step step, bool passed, string notes, string evidencePath, bool save, bool force)
    {
        lock (s)
        {
            var existing = s.Results.FirstOrDefault(r => r.StepId == step.Id);
            if (existing != null && !force)
                s.Results.Remove(existing);

            s.Results.Add(new StepResult
            {
                StepId = step.Id,
                Passed = passed,
                Notes = notes,
                EvidencePath = evidencePath,
                CompletedAt = DateTime.Now
            });
        }

        s.Progress = Helpers.CalcProgress(s);

        if (s.Progress == 1.0)
        {
            s.Status = "Complete";
            s.CompletedAt = DateTime.Now;
            ActiveCount--;
            SessionCompleted?.Invoke(this, s);
        }

        if (save)
            Save(s);

        MetricsCollector.Record("step_completed");
    }

    public void Abandon(Guid id)
    {
        var s = _sessions[id];
        s.Status = "abandoned";
        ActiveCount--;
        Save(s);
    }

    private void Sweep()
    {
        foreach (var s in _sessions.Values)
        {
            if (s.Status == "active" && DateTime.Now - s.StartedAt > TimeSpan.FromHours(8))
            {
                s.Status = "abandoned";
                ActiveCount--;
                Save(s);
            }
        }

        foreach (var kv in _sessions)
        {
            if (kv.Value.Status != "active" && DateTime.Now - kv.Value.StartedAt > TimeSpan.FromDays(1))
                _sessions.Remove(kv.Key);
        }
    }

    private void Save(Session s)
    {
        var json = Helpers.ToJson(s.Results);
        var completed = s.CompletedAt.HasValue ? "'" + s.CompletedAt.Value.ToString("o") + "'" : "NULL";

        Db.Exec("INSERT OR REPLACE INTO sessions (id, procedure_id, tech_name, tech_email, status, started_at, completed_at, data) VALUES ('"
            + s.Id + "','" + s.ProcedureId + "','" + s.TechnicianName + "','" + s.TechnicianEmail + "','"
            + s.Status + "','" + s.StartedAt.ToString("o") + "'," + completed + ",'" + json + "')");
    }

    private void LoadFromDb()
    {
        try
        {
            var rows = Db.Query("SELECT * FROM sessions WHERE status = 'active'");
            foreach (var row in rows)
            {
                var s = new Session
                {
                    Id = Guid.Parse((string)row["id"]),
                    ProcedureId = Guid.Parse((string)row["procedure_id"]),
                    TechnicianName = (string)row["tech_name"],
                    TechnicianEmail = (string)row["tech_email"],
                    Status = (string)row["status"],
                    StartedAt = DateTime.Parse((string)row["started_at"]),
                    Results = Helpers.FromJson<List<StepResult>>((string)row["data"])
                };
                _sessions[s.Id] = s;
                ActiveCount++;
            }
        }
        catch
        {
        }
    }
}
