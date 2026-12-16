using FieldGuide.Core.Domain;

namespace FieldGuide.Core.Validation;

/// <summary>
/// Validates a procedure before it is published. Returns every problem found rather than
/// stopping at the first, so authors can fix them in one pass.
/// </summary>
public static class ProcedureValidator
{
    public const int MaxSteps = 200;
    public const int MaxNameLength = 120;

    public static IReadOnlyList<string> Validate(Procedure procedure)
    {
        ArgumentNullException.ThrowIfNull(procedure);

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(procedure.Name))
        {
            errors.Add("Name is required.");
        }
        else if (procedure.Name.Length > MaxNameLength)
        {
            errors.Add($"Name must be {MaxNameLength} characters or fewer.");
        }

        if (procedure.Version < 1)
        {
            errors.Add("Version must be 1 or greater.");
        }

        if (procedure.Steps.Count == 0)
        {
            errors.Add("A procedure needs at least one step.");
        }
        else if (procedure.Steps.Count > MaxSteps)
        {
            errors.Add($"A procedure can have at most {MaxSteps} steps.");
        }

        if (procedure.Steps.Count > 0 && procedure.RequiredStepCount == 0)
        {
            errors.Add("At least one step must be required.");
        }

        var duplicateOrders = procedure.Steps
            .GroupBy(s => s.Order)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .OrderBy(order => order);

        foreach (var order in duplicateOrders)
        {
            errors.Add($"Step order {order} is used more than once.");
        }

        if (procedure.Steps.Any(s => string.IsNullOrWhiteSpace(s.Title)))
        {
            errors.Add("Every step needs a title.");
        }

        return errors;
    }
}
