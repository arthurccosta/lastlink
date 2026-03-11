using LastLink.Anticipation.Application.DTOs;
using LastLink.Anticipation.Domain.Entities;

namespace LastLink.Anticipation.Application.Mappings;

public static class AnticipationMappings
{
    public static AnticipationResponse ToResponse(this Domain.Entities.Anticipation entity) =>
        new(
            entity.Id,
            entity.CreatorId,
            entity.ValorSolicitado,
            entity.Taxa,
            entity.ValorLiquido,
            entity.DataSolicitacao,
            entity.Status.ToString().ToLowerInvariant(),
            entity.CreatedAt,
            entity.UpdatedAt
        );
}
