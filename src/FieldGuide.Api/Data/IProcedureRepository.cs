using FieldGuide.Core.Domain;

namespace FieldGuide.Api.Data;

public interface IProcedureRepository
{
    /// <returns>The procedure, or <c>null</c> if no procedure has that id.</returns>
    Task<Procedure> GetAsync(Guid id, CancellationToken cancellationToken);

    Task<IReadOnlyList<Procedure>> ListAsync(CancellationToken cancellationToken);

    Task AddAsync(Procedure procedure, CancellationToken cancellationToken);
}
