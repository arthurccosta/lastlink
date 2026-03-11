namespace LastLink.Anticipation.Application.DTOs;

public record CreateAnticipationRequest(
    Guid CreatorId,
    decimal ValorSolicitado,
    DateTime DataSolicitacao
);
