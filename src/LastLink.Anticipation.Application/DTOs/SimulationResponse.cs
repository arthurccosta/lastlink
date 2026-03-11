namespace LastLink.Anticipation.Application.DTOs;

public record SimulationResponse(
    decimal ValorSolicitado,
    decimal Taxa,
    decimal ValorLiquido
);
