using LastLink.Anticipation.Domain.Entities;

namespace LastLink.Anticipation.Domain.Interfaces;

public interface IAnticipationRepository
{
    Task<Entities.Anticipation?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<Entities.Anticipation>> GetByCreatorIdAsync(Guid creatorId, CancellationToken ct = default);
    Task<(IReadOnlyList<Entities.Anticipation> Items, int TotalCount)> GetByCreatorIdPagedAsync(
        Guid creatorId, int page, int pageSize, CancellationToken ct = default);
    Task<bool> HasPendingRequestAsync(Guid creatorId, CancellationToken ct = default);
    Task AddAsync(Entities.Anticipation anticipation, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
