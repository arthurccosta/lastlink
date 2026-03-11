using Asp.Versioning;
using LastLink.Anticipation.Application.Common;
using LastLink.Anticipation.Application.DTOs;
using LastLink.Anticipation.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LastLink.Anticipation.API.Controllers.V1;

/// <summary>
/// Gerencia solicitacoes de antecipacao de recebiveis dos criadores.
/// </summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/anticipations")]
[Produces("application/json")]
public class AnticipationsController : ControllerBase
{
    private readonly IAnticipationService _service;

    public AnticipationsController(IAnticipationService service)
    {
        _service = service;
    }

    /// <summary>
    /// Cria uma nova solicitacao de antecipacao.
    /// </summary>
    /// <remarks>
    /// Regras de negocio:
    /// - Valor solicitado deve ser maior que R$ 100,00
    /// - Um criador nao pode ter mais de uma solicitacao pendente ao mesmo tempo
    /// - Taxa de 5% e aplicada automaticamente sobre o valor solicitado
    /// </remarks>
    /// <param name="request">Dados da solicitacao</param>
    /// <param name="ct">Token de cancelamento</param>
    /// <returns>Solicitacao criada com taxa e valor liquido calculados</returns>
    /// <response code="201">Solicitacao criada com sucesso</response>
    /// <response code="400">Dados invalidos (valor abaixo do minimo, creator_id vazio, etc.)</response>
    /// <response code="409">Criador ja possui uma solicitacao pendente</response>
    [HttpPost]
    [ProducesResponseType(typeof(AnticipationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create(
        [FromBody] CreateAnticipationRequest request,
        CancellationToken ct)
    {
        var result = await _service.CreateAsync(request, ct);
        return result.IsSuccess
            ? CreatedAtAction(nameof(GetByCreator), new { creatorId = result.Value!.CreatorId }, result.Value)
            : ToErrorResponse(result.Error!);
    }

    /// <summary>
    /// Lista solicitacoes de antecipacao de um criador com paginacao.
    /// </summary>
    /// <param name="creatorId">ID do criador</param>
    /// <param name="page">Numero da pagina (default: 1)</param>
    /// <param name="pageSize">Itens por pagina (default: 10, max: 50)</param>
    /// <param name="ct">Token de cancelamento</param>
    /// <returns>Lista paginada de solicitacoes</returns>
    /// <response code="200">Lista paginada retornada com sucesso</response>
    /// <response code="400">Creator ID invalido ou parametros de paginacao fora do range</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<AnticipationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetByCreator(
        [FromQuery(Name = "creator_id")] Guid creatorId,
        [FromQuery(Name = "page")] int page = 1,
        [FromQuery(Name = "page_size")] int pageSize = 10,
        CancellationToken ct = default)
    {
        var result = await _service.GetByCreatorIdPagedAsync(creatorId, page, pageSize, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : ToErrorResponse(result.Error!);
    }

    /// <summary>
    /// Aprova uma solicitacao de antecipacao pendente.
    /// </summary>
    /// <param name="id">ID da solicitacao</param>
    /// <param name="ct">Token de cancelamento</param>
    /// <returns>Solicitacao atualizada com status aprovada</returns>
    /// <response code="200">Solicitacao aprovada com sucesso</response>
    /// <response code="404">Solicitacao nao encontrada</response>
    /// <response code="422">Solicitacao nao esta pendente (ja aprovada ou recusada)</response>
    [HttpPatch("{id:guid}/approve")]
    [ProducesResponseType(typeof(AnticipationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken ct)
    {
        var result = await _service.ApproveAsync(id, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : ToErrorResponse(result.Error!);
    }

    /// <summary>
    /// Recusa uma solicitacao de antecipacao pendente.
    /// </summary>
    /// <param name="id">ID da solicitacao</param>
    /// <param name="ct">Token de cancelamento</param>
    /// <returns>Solicitacao atualizada com status recusada</returns>
    /// <response code="200">Solicitacao recusada com sucesso</response>
    /// <response code="404">Solicitacao nao encontrada</response>
    /// <response code="422">Solicitacao nao esta pendente (ja aprovada ou recusada)</response>
    [HttpPatch("{id:guid}/reject")]
    [ProducesResponseType(typeof(AnticipationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, CancellationToken ct)
    {
        var result = await _service.RejectAsync(id, ct);
        return result.IsSuccess
            ? Ok(result.Value)
            : ToErrorResponse(result.Error!);
    }

    /// <summary>
    /// Simula uma antecipacao sem persistir. Calcula taxa e valor liquido.
    /// </summary>
    /// <param name="valorSolicitado">Valor bruto a ser antecipado (deve ser maior que R$ 100,00)</param>
    /// <returns>Taxa e valor liquido calculados</returns>
    /// <response code="200">Simulacao realizada com sucesso</response>
    /// <response code="400">Valor abaixo do minimo permitido</response>
    [HttpGet("simulate")]
    [ProducesResponseType(typeof(SimulationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Simulate([FromQuery(Name = "valor_solicitado")] decimal valorSolicitado)
    {
        var result = _service.Simulate(valorSolicitado);
        return result.IsSuccess
            ? Ok(result.Value)
            : ToErrorResponse(result.Error!);
    }

    private IActionResult ToErrorResponse(Error error)
    {
        var (statusCode, title, type) = error.Code switch
        {
            "VALIDATION_ERROR" => (StatusCodes.Status400BadRequest, "Validation Error",
                "https://tools.ietf.org/html/rfc7231#section-6.5.1"),
            "NOT_FOUND" => (StatusCodes.Status404NotFound, "Not Found",
                "https://tools.ietf.org/html/rfc7231#section-6.5.4"),
            "CONFLICT" => (StatusCodes.Status409Conflict, "Conflict",
                "https://tools.ietf.org/html/rfc7231#section-6.5.8"),
            _ => (StatusCodes.Status500InternalServerError, "Internal Server Error",
                "https://tools.ietf.org/html/rfc7231#section-6.6.1")
        };

        var problemDetails = new ProblemDetails
        {
            Type = type,
            Title = title,
            Status = statusCode,
            Detail = error.Message,
            Instance = HttpContext.Request.Path
        };

        var correlationId = HttpContext.Items["CorrelationId"] as string;
        if (correlationId is not null)
            problemDetails.Extensions["correlationId"] = correlationId;

        return StatusCode(statusCode, problemDetails);
    }
}
