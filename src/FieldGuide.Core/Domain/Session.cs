#nullable disable
namespace FieldGuide.Core.Domain;

// A technician working through a procedure.
public class Session
{
    public Guid Id;
    public Guid ProcedureId;
    public string TechnicianName;
    public string TechnicianEmail;
    public DateTime StartedAt;
    public DateTime? CompletedAt;
    public string Status;
    public List<StepResult> Results = new List<StepResult>();
    public double Progress;
    public Procedure Procedure;
    public bool notified;

    // public bool IsOverdue() => DateTime.Now - StartedAt > TimeSpan.FromHours(4);
}
