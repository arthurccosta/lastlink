using FluentValidation;
using LastLink.Anticipation.Application.Common;
using LastLink.Anticipation.Application.DTOs;
using LastLink.Anticipation.Application.Interfaces;
using LastLink.Anticipation.Application.Mappings;
using LastLink.Anticipation.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace LastLink.Anticipation.Application.Services;

public class AnticipationService : IAnticipationService
{
    private readonly IAnticipationRepository _repository;
    private readonly IValidator<CreateAnticipationRequest> _validator;
    private readonly ILogger<AnticipationService> _logger;

    public AnticipationService(
        IAnticipationRepository repository,
        IValidator<CreateAnticipationRequest> validator,
        ILogger<AnticipationService> logger)
    {
        _repository = repository;
        _validator = validator;
        _logger = logger;
    }

    public async Task<Result<AnticipationResponse>> CreateAsync(
        CreateAnticipationRequest request, CancellationToken ct = default)
    {
        var validation = await _validator.ValidateAsync(request, ct);
        if (!validation.IsValid)
        {
            var message = string.Join("; ", validation.Errors.Select(e => e.ErrorMessage));
            _logger.LogWarning("Validacao falhou para criador {CreatorId}: {Errors}", request.CreatorId, message);
            return Error.Validation(message);
        }

        var hasPending = await _repository.HasPendingRequestAsync(request.CreatorId, ct);
        if (hasPending)
        {
            _logger.LogWarning("Criador {CreatorId} ja possui solicitacao pendente", request.CreatorId);
            return Error.Conflict("Este criador ja possui uma solicitacao pendente.");
        }

        var anticipation = Domain.Entities.Anticipation.Create(
            request.CreatorId,
            request.ValorSolicitado,
            request.DataSolicitacao);

        await _repository.AddAsync(anticipation, ct);
        await _repository.SaveChangesAsync(ct);

        _logger.LogInformation(
            "Antecipacao {AnticipationId} criada para criador {CreatorId} — valor: {Valor}, taxa: {Taxa}, liquido: {Liquido}",
            anticipation.Id, anticipation.CreatorId, anticipation.ValorSolicitado, anticipation.Taxa, anticipation.ValorLiquido);

        return anticipation.ToResponse();
    }

    public async Task<Result<IReadOnlyList<AnticipationResponse>>> GetByCreatorIdAsync(
        Guid creatorId, CancellationToken ct = default)
    {
        if (creatorId == Guid.Empty)
            return Error.Validation("Creator ID e obrigatorio.");

        var entities = await _repository.GetByCreatorIdAsync(creatorId, ct);
        IReadOnlyList<AnticipationResponse> responses = entities.Select(e => e.ToResponse()).ToList().AsReadOnly();
        return Result<IReadOnlyList<AnticipationResponse>>.Success(responses);
    }

    public async Task<Result<PagedResult<AnticipationResponse>>> GetByCreatorIdPagedAsync(
        Guid creatorId, int page = 1, int pageSize = 10, CancellationToken ct = default)
    {
        if (creatorId == Guid.Empty)
            return Error.Validation("Creator ID e obrigatorio.");
        if (page < 1)
            return Error.Validation("Pagina deve ser maior ou igual a 1.");
        if (pageSize < 1 || pageSize > 50)
            return Error.Validation("Tamanho da pagina deve estar entre 1 e 50.");

        var (entities, totalCount) = await _repository.GetByCreatorIdPagedAsync(creatorId, page, pageSize, ct);
        var responses = entities.Select(e => e.ToResponse()).ToList().AsReadOnly();
        return new PagedResult<AnticipationResponse>(responses, page, pageSize, totalCount);
    }

    public async Task<Result<AnticipationResponse>> ApproveAsync(Guid id, CancellationToken ct = default)
    {
        var anticipation = await _repository.GetByIdAsync(id, ct);
        if (anticipation is null)
            return Error.NotFound("Solicitacao nao encontrada.");

        anticipation.Approve();
        await _repository.SaveChangesAsync(ct);

        _logger.LogInformation("Antecipacao {AnticipationId} aprovada para criador {CreatorId}", id, anticipation.CreatorId);

        return anticipation.ToResponse();
    }

    public async Task<Result<AnticipationResponse>> RejectAsync(Guid id, CancellationToken ct = default)
    {
        var anticipation = await _repository.GetByIdAsync(id, ct);
        if (anticipation is null)
            return Error.NotFound("Solicitacao nao encontrada.");

        anticipation.Reject();
        await _repository.SaveChangesAsync(ct);

        _logger.LogInformation("Antecipacao {AnticipationId} recusada para criador {CreatorId}", id, anticipation.CreatorId);

        return anticipation.ToResponse();
    }

    public Result<SimulationResponse> Simulate(decimal valorSolicitado)
    {
        if (valorSolicitado <= Domain.Entities.Anticipation.MinimumRequestValue)
            return Error.Validation(
                $"Valor solicitado deve ser maior que R$ {Domain.Entities.Anticipation.MinimumRequestValue:F2}.");

        var (taxa, valorLiquido) = Domain.Entities.Anticipation.Simulate(valorSolicitado);
        return new SimulationResponse(valorSolicitado, taxa, valorLiquido);
    }
}
