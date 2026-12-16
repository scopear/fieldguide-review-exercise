namespace FieldGuide.Core.Domain;

/// <summary>
/// A single instruction within a <see cref="Procedure"/>.
/// </summary>
/// <param name="Id">Stable identifier for the step.</param>
/// <param name="Order">1-based position within the procedure.</param>
/// <param name="Title">Short label shown to the technician.</param>
/// <param name="Instructions">Full instruction text.</param>
/// <param name="IsRequired">Whether the step must pass for the session to complete.</param>
/// <param name="RequiresEvidence">Whether a photo must be attached when the step is completed.</param>
public sealed record Step(
    Guid Id,
    int Order,
    string Title,
    string Instructions,
    bool IsRequired,
    bool RequiresEvidence);
