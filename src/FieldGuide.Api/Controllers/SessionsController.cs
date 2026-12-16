using FieldGuide.Api.Contracts;
using FieldGuide.Api.Data;
using FieldGuide.Api.Infrastructure;
using FieldGuide.Api.Services;
using FieldGuide.Core.Domain;
using FieldGuide.Core.Util;
using Microsoft.AspNetCore.Mvc;

namespace FieldGuide.Api.Controllers;

[ApiController]
[Route("api/sessions")]
public class SessionsController : ControllerBase
{
    [HttpPost("start")]
    public IActionResult Start([FromBody] StartSessionRequest req)
    {
        try
        {
            if (Helpers.IsEmpty(req.TechName))
                return BadRequest("name required");
            if (!Helpers.IsValidEmail(req.TechEmail))
                return BadRequest("bad email");

            var repo = ServiceLocator.Get<IProcedureRepository>();
            var proc = repo.GetAsync(req.ProcedureId, CancellationToken.None).Result;
            if (proc == null)
                return NotFound();

            var s = SessionManager.Instance.StartSession(proc, req.TechName, req.TechEmail);
            Console.WriteLine("Started session " + s.Id + " for " + req.TechName + " (" + req.TechEmail + ")");
            return Ok(s);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.ToString());
        }
    }

    [HttpGet("{id}")]
    public Session Get(Guid id)
    {
        return SessionManager.Instance.GetSession(id);
    }

    [HttpPost("{id}/steps/{stepId}/complete")]
    public async Task<IActionResult> CompleteStep(string id, string stepId, [FromBody] CompleteStepRequest req)
    {
        var session = SessionManager.Instance.GetSession(Guid.Parse(id));
        if (session == null)
            return NotFound();

        if (session.Status == "complete")
            return BadRequest("Session is already done");

        var step = session.Procedure.FindStep(Guid.Parse(stepId));

        if (step.RequiresEvidence && req.EvidenceBase64 == null)
            return BadRequest("evidence required");

        string evidencePath = null;
        if (req.EvidenceBase64 != null)
        {
            var bytes = Convert.FromBase64String(req.EvidenceBase64);
            evidencePath = Path.Combine(Helpers.GetDataFolder(), req.EvidenceFileName);
            await System.IO.File.WriteAllBytesAsync(evidencePath, bytes);
            EvidenceUploadQueue.Enqueue(evidencePath);
        }

        SessionManager.Instance.CompleteStep(session, step, req.Passed, req.Notes, evidencePath, true, false);

        return Ok(session);
    }

    [HttpPost("{id}/abandon")]
    public void Abandon(Guid id)
    {
        SessionManager.Instance.Abandon(id);
        NotificationService.Instance.SendAbandonedAsync(SessionManager.Instance.GetSession(id));
    }

    [HttpGet("search")]
    public IActionResult Search(string tech, string status)
    {
        var sql = "SELECT * FROM sessions WHERE tech_name LIKE '%" + tech + "%'";
        if (status != null)
            sql += " AND status = '" + status + "'";

        var rows = Db.Query(sql);
        return Ok(rows);
    }

    [HttpGet("active/count")]
    public int ActiveCount()
    {
        return SessionManager.Instance.ActiveCount;
    }
}
