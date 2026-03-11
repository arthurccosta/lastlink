using LastLink.Anticipation.Domain.Enums;
using LastLink.Anticipation.Domain.Exceptions;

namespace LastLink.Anticipation.Domain.Entities;

public class Anticipation
{
    public Guid Id { get; private set; }
    public Guid CreatorId { get; private set; }
    public decimal ValorSolicitado { get; private set; }
    public decimal Taxa { get; private set; }
    public decimal ValorLiquido { get; private set; }
    public DateTime DataSolicitacao { get; private set; }
    public AnticipationStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private const decimal FeeRate = 0.05m;
    public const decimal MinimumRequestValue = 100.00m;

    private Anticipation() { }

    public static Anticipation Create(Guid creatorId, decimal valorSolicitado, DateTime dataSolicitacao)
    {
        if (creatorId == Guid.Empty)
            throw new DomainException("Creator ID nao pode ser vazio.");

        if (valorSolicitado <= MinimumRequestValue)
            throw new DomainException($"Valor solicitado deve ser maior que R$ {MinimumRequestValue:F2}.");

        var taxa = Math.Round(valorSolicitado * FeeRate, 2);

        return new Anticipation
        {
            Id = Guid.NewGuid(),
            CreatorId = creatorId,
            ValorSolicitado = valorSolicitado,
            Taxa = taxa,
            ValorLiquido = valorSolicitado - taxa,
            DataSolicitacao = dataSolicitacao,
            Status = AnticipationStatus.Pendente,
            CreatedAt = DateTime.UtcNow
        };
    }

    public void Approve()
    {
        if (Status != AnticipationStatus.Pendente)
            throw new DomainException("Somente solicitacoes pendentes podem ser aprovadas.");

        Status = AnticipationStatus.Aprovada;
        UpdatedAt = DateTime.UtcNow;
    }

    public void Reject()
    {
        if (Status != AnticipationStatus.Pendente)
            throw new DomainException("Somente solicitacoes pendentes podem ser recusadas.");

        Status = AnticipationStatus.Recusada;
        UpdatedAt = DateTime.UtcNow;
    }

    public static (decimal taxa, decimal valorLiquido) Simulate(decimal valorSolicitado)
    {
        if (valorSolicitado <= MinimumRequestValue)
            throw new DomainException($"Valor solicitado deve ser maior que R$ {MinimumRequestValue:F2}.");

        var taxa = Math.Round(valorSolicitado * FeeRate, 2);
        return (taxa, valorSolicitado - taxa);
    }
}
