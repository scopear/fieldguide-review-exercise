namespace FieldGuide.Core.Domain;

/// <summary>
/// A published, versioned set of steps that a technician follows in the field.
/// Procedures are immutable: editing one means publishing a new version.
/// </summary>
public sealed record Procedure(
    Guid Id,
    string Name,
    int Version,
    IReadOnlyList<Step> Steps)
{
    public Step? FindStep(Guid stepId) => Steps.FirstOrDefault(s => s.Id == stepId);

    public int RequiredStepCount => Steps.Count(s => s.IsRequired);
}
