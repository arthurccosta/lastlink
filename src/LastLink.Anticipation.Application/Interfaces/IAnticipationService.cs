using LastLink.Anticipation.Application.Common;
using LastLink.Anticipation.Application.DTOs;

namespace LastLink.Anticipation.Application.Interfaces;

public interface IAnticipationService
{
    Task<Result<AnticipationResponse>> CreateAsync(CreateAnticipationRequest request, CancellationToken ct = default);
    Task<Result<IReadOnlyList<AnticipationResponse>>> GetByCreatorIdAsync(Guid creatorId, CancellationToken ct = default);
    Task<Result<PagedResult<AnticipationResponse>>> GetByCreatorIdPagedAsync(Guid creatorId, int page = 1, int pageSize = 10, CancellationToken ct = default);
    Task<Result<AnticipationResponse>> ApproveAsync(Guid id, CancellationToken ct = default);
    Task<Result<AnticipationResponse>> RejectAsync(Guid id, CancellationToken ct = default);
    Result<SimulationResponse> Simulate(decimal valorSolicitado);
}
