using FieldGuide.Api.Contracts;
using FieldGuide.Api.Data;
using FieldGuide.Core.Domain;
using FieldGuide.Core.Validation;
using Microsoft.AspNetCore.Mvc;

namespace FieldGuide.Api.Controllers;

[ApiController]
[Route("api/procedures")]
public sealed class ProceduresController : ControllerBase
{
    private readonly IProcedureRepository _repository;

    public ProceduresController(IProcedureRepository repository)
    {
        _repository = repository;
    }

    [HttpGet]
    public Task<IReadOnlyList<Procedure>> List(CancellationToken cancellationToken) =>
        _repository.ListAsync(cancellationToken);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Procedure>> Get(Guid id, CancellationToken cancellationToken)
    {
        var procedure = await _repository.GetAsync(id, cancellationToken);
        return procedure is null ? NotFound() : procedure;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProcedureRequest request, CancellationToken cancellationToken)
    {
        var procedure = request.ToProcedure();

        var errors = ProcedureValidator.Validate(procedure);
        if (errors.Count > 0)
        {
            return BadRequest(new { errors });
        }

        await _repository.AddAsync(procedure, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = procedure.Id }, procedure);
    }
}
