namespace LastLink.Anticipation.Application.DTOs;

public record AnticipationResponse(
    Guid Id,
    Guid CreatorId,
    decimal ValorSolicitado,
    decimal Taxa,
    decimal ValorLiquido,
    DateTime DataSolicitacao,
    string Status,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
