using FieldGuide.Core.Domain;
using FieldGuide.Core.Validation;

namespace FieldGuide.Tests;

[TestFixture]
public class ProcedureValidatorTests
{
    private static Step NewStep(int order, string title = "Step", bool required = true) =>
        new(Guid.NewGuid(), order, title, "Do the thing.", required, RequiresEvidence: false);

    private static Procedure NewProcedure(string name = "Inspect pump", int version = 1, params Step[] steps) =>
        new(Guid.NewGuid(), name, version, steps.Length == 0 ? new[] { NewStep(1) } : steps);

    [Test]
    public void Valid_procedure_has_no_errors()
    {
        var procedure = NewProcedure(steps: new[] { NewStep(1), NewStep(2) });

        Assert.That(ProcedureValidator.Validate(procedure), Is.Empty);
    }

    [TestCase("")]
    [TestCase("   ")]
    public void Name_is_required(string name)
    {
        var errors = ProcedureValidator.Validate(NewProcedure(name: name));

        Assert.That(errors, Does.Contain("Name is required."));
    }

    [Test]
    public void Name_longer_than_limit_is_rejected()
    {
        var errors = ProcedureValidator.Validate(NewProcedure(name: new string('x', ProcedureValidator.MaxNameLength + 1)));

        Assert.That(errors, Has.Count.EqualTo(1));
    }

    [Test]
    public void Procedure_with_no_steps_is_rejected()
    {
        var procedure = new Procedure(Guid.NewGuid(), "Empty", 1, Array.Empty<Step>());

        Assert.That(ProcedureValidator.Validate(procedure), Is.EqualTo(new[] { "A procedure needs at least one step." }));
    }

    [Test]
    public void Procedure_with_only_optional_steps_is_rejected()
    {
        var procedure = NewProcedure(steps: new[] { NewStep(1, required: false) });

        Assert.That(ProcedureValidator.Validate(procedure), Does.Contain("At least one step must be required."));
    }

    [Test]
    public void Each_duplicate_step_order_is_reported_once()
    {
        var procedure = NewProcedure(steps: new[] { NewStep(1), NewStep(1), NewStep(1), NewStep(2), NewStep(2) });

        var errors = ProcedureValidator.Validate(procedure);

        Assert.That(errors, Is.EqualTo(new[]
        {
            "Step order 1 is used more than once.",
            "Step order 2 is used more than once.",
        }));
    }

    [Test]
    public void All_problems_are_reported_together()
    {
        var procedure = new Procedure(Guid.NewGuid(), "", 0, new[] { NewStep(1, title: " ") });

        var errors = ProcedureValidator.Validate(procedure);

        Assert.That(errors, Has.Count.EqualTo(3));
    }
}
