using FieldGuide.Api.Contracts;
using FieldGuide.Api.Controllers;
using FieldGuide.Api.Data;
using FieldGuide.Core.Domain;
using Microsoft.AspNetCore.Mvc;

namespace FieldGuide.Tests;

[TestFixture]
public class ProceduresControllerTests
{
    private IProcedureRepository _repository = null!;
    private ProceduresController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _repository = Substitute.For<IProcedureRepository>();
        _controller = new ProceduresController(_repository);
    }

    [Test]
    public async Task Get_returns_not_found_for_unknown_procedure()
    {
        _repository.GetAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>()).Returns((Procedure)null!);

        var result = await _controller.Get(Guid.NewGuid(), CancellationToken.None);

        Assert.That(result.Result, Is.InstanceOf<NotFoundResult>());
    }

    [Test]
    public async Task Get_returns_the_procedure_when_it_exists()
    {
        var procedure = new Procedure(Guid.NewGuid(), "Inspect pump", 1, Array.Empty<Step>());
        _repository.GetAsync(procedure.Id, Arg.Any<CancellationToken>()).Returns(procedure);

        var result = await _controller.Get(procedure.Id, CancellationToken.None);

        Assert.That(result.Value, Is.SameAs(procedure));
    }

    [Test]
    public async Task Create_rejects_an_invalid_procedure_without_saving_it()
    {
        var request = new CreateProcedureRequest("", new[] { new CreateStepRequest("Step", "Do it") });

        var result = await _controller.Create(request, CancellationToken.None);

        Assert.That(result, Is.InstanceOf<BadRequestObjectResult>());
        await _repository.DidNotReceiveWithAnyArgs().AddAsync(default!, default);
    }

    [Test]
    public async Task Create_saves_a_valid_procedure_with_numbered_steps()
    {
        var request = new CreateProcedureRequest("Inspect pump", new[]
        {
            new CreateStepRequest("Isolate", "Close the valves"),
            new CreateStepRequest("Inspect", "Check the seal", RequiresEvidence: true),
        });

        var result = await _controller.Create(request, CancellationToken.None);

        Assert.That(result, Is.InstanceOf<CreatedAtActionResult>());
        await _repository.Received(1).AddAsync(
            Arg.Is<Procedure>(p =>
                p.Name == "Inspect pump" &&
                p.Version == 1 &&
                p.Steps.Select(s => s.Order).SequenceEqual(new[] { 1, 2 })),
            Arg.Any<CancellationToken>());
    }
}
