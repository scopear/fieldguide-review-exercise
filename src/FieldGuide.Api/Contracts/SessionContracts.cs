namespace FieldGuide.Api.Contracts;

public class StartSessionRequest
{
    public Guid ProcedureId { get; set; }
    public string TechName { get; set; }
    public string TechEmail { get; set; }
}

public class CompleteStepRequest
{
    public bool Passed { get; set; }
    public string Notes { get; set; }
    public string EvidenceFileName { get; set; }
    public string EvidenceBase64 { get; set; }
}
