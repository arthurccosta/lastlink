using LastLink.Anticipation.Domain.Enums;
using LastLink.Anticipation.Domain.Interfaces;
using LastLink.Anticipation.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace LastLink.Anticipation.Infrastructure.Repositories;

public class AnticipationRepository : IAnticipationRepository
{
    private readonly AppDbContext _context;

    public AnticipationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Domain.Entities.Anticipation?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => await _context.Anticipations.FindAsync(new object[] { id }, ct);

    public async Task<IReadOnlyList<Domain.Entities.Anticipation>> GetByCreatorIdAsync(
        Guid creatorId, CancellationToken ct = default)
        => await _context.Anticipations
            .Where(a => a.CreatorId == creatorId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(ct);

    public async Task<(IReadOnlyList<Domain.Entities.Anticipation> Items, int TotalCount)> GetByCreatorIdPagedAsync(
        Guid creatorId, int page, int pageSize, CancellationToken ct = default)
    {
        var query = _context.Anticipations
            .Where(a => a.CreatorId == creatorId)
            .OrderByDescending(a => a.CreatedAt);

        var totalCount = await query.CountAsync(ct);
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items.AsReadOnly(), totalCount);
    }

    public async Task<bool> HasPendingRequestAsync(Guid creatorId, CancellationToken ct = default)
        => await _context.Anticipations
            .AnyAsync(a => a.CreatorId == creatorId
                && a.Status == AnticipationStatus.Pendente, ct);

    public async Task AddAsync(Domain.Entities.Anticipation anticipation, CancellationToken ct = default)
        => await _context.Anticipations.AddAsync(anticipation, ct);

    public async Task SaveChangesAsync(CancellationToken ct = default)
        => await _context.SaveChangesAsync(ct);
}
