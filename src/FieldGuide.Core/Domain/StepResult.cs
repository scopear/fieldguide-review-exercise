namespace FieldGuide.Core.Domain;

public class StepResult
{
    public Guid StepId { get; set; }
    public bool Passed { get; set; }
    public string? Notes { get; set; }
    public string? EvidencePath { get; set; }
    public DateTime CompletedAt { get; set; }
}
