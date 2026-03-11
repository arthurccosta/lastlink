using FluentValidation;
using LastLink.Anticipation.Application.DTOs;
using LastLink.Anticipation.Domain.Entities;

namespace LastLink.Anticipation.Application.Validators;

public class CreateAnticipationRequestValidator : AbstractValidator<CreateAnticipationRequest>
{
    public CreateAnticipationRequestValidator()
    {
        RuleFor(x => x.CreatorId)
            .NotEmpty()
            .WithMessage("Creator ID e obrigatorio.");

        RuleFor(x => x.ValorSolicitado)
            .GreaterThan(Domain.Entities.Anticipation.MinimumRequestValue)
            .WithMessage($"Valor solicitado deve ser maior que R$ {Domain.Entities.Anticipation.MinimumRequestValue:F2}.");

        RuleFor(x => x.DataSolicitacao)
            .NotEmpty()
            .WithMessage("Data da solicitacao e obrigatoria.");
    }
}
