using FieldGuide.Core.Domain;

namespace FieldGuide.Api.Contracts;

public sealed record CreateStepRequest(
    string Title,
    string Instructions,
    bool IsRequired = true,
    bool RequiresEvidence = false);

public sealed record CreateProcedureRequest(string Name, IReadOnlyList<CreateStepRequest> Steps)
{
    /// <summary>Builds a new version-1 procedure, numbering steps in the order they were sent.</summary>
    public Procedure ToProcedure() => new(
        Guid.NewGuid(),
        Name?.Trim(),
        Version: 1,
        (Steps ?? Array.Empty<CreateStepRequest>())
            .Select((s, index) => new Step(Guid.NewGuid(), index + 1, s.Title?.Trim(), s.Instructions ?? "", s.IsRequired, s.RequiresEvidence))
            .ToList());
}
