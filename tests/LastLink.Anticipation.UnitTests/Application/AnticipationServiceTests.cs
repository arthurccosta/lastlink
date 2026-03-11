using FluentAssertions;
using FluentValidation;
using LastLink.Anticipation.Application.DTOs;
using LastLink.Anticipation.Application.Services;
using LastLink.Anticipation.Application.Validators;
using LastLink.Anticipation.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using DomainEntities = LastLink.Anticipation.Domain.Entities;

namespace LastLink.Anticipation.UnitTests.Application;

public class AnticipationServiceTests
{
    private readonly Mock<IAnticipationRepository> _repoMock;
    private readonly IValidator<CreateAnticipationRequest> _validator;
    private readonly AnticipationService _service;

    public AnticipationServiceTests()
    {
        _repoMock = new Mock<IAnticipationRepository>();
        _validator = new CreateAnticipationRequestValidator();
        var logger = Mock.Of<ILogger<AnticipationService>>();
        _service = new AnticipationService(_repoMock.Object, _validator, logger);
    }

    [Fact]
    public async Task CreateAsync_WithValidRequest_ShouldReturnSuccess()
    {
        _repoMock.Setup(r => r.HasPendingRequestAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new CreateAnticipationRequest(Guid.NewGuid(), 500m, DateTime.UtcNow);
        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ValorLiquido.Should().Be(475m);
        result.Value.Status.Should().Be("pendente");
        _repoMock.Verify(r => r.AddAsync(It.IsAny<DomainEntities.Anticipation>(),
            It.IsAny<CancellationToken>()), Times.Once);
        _repoMock.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_WhenCreatorHasPending_ShouldReturnConflict()
    {
        _repoMock.Setup(r => r.HasPendingRequestAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new CreateAnticipationRequest(Guid.NewGuid(), 500m, DateTime.UtcNow);
        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("CONFLICT");
    }

    [Fact]
    public async Task CreateAsync_WithInvalidValue_ShouldReturnValidationError()
    {
        var request = new CreateAnticipationRequest(Guid.NewGuid(), 50m, DateTime.UtcNow);
        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public async Task CreateAsync_WithEmptyCreatorId_ShouldReturnValidationError()
    {
        var request = new CreateAnticipationRequest(Guid.Empty, 500m, DateTime.UtcNow);
        var result = await _service.CreateAsync(request);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public async Task GetByCreatorIdAsync_WithEmptyId_ShouldReturnValidationError()
    {
        var result = await _service.GetByCreatorIdAsync(Guid.Empty);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public async Task GetByCreatorIdAsync_WithValidId_ShouldReturnList()
    {
        var creatorId = Guid.NewGuid();
        var entity = DomainEntities.Anticipation.Create(creatorId, 500m, DateTime.UtcNow);
        _repoMock.Setup(r => r.GetByCreatorIdAsync(creatorId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<DomainEntities.Anticipation> { entity }.AsReadOnly());

        var result = await _service.GetByCreatorIdAsync(creatorId);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Should().HaveCount(1);
    }

    [Fact]
    public async Task GetByCreatorIdPagedAsync_WithValidId_ShouldReturnPagedResult()
    {
        var creatorId = Guid.NewGuid();
        var entity = DomainEntities.Anticipation.Create(creatorId, 500m, DateTime.UtcNow);
        _repoMock.Setup(r => r.GetByCreatorIdPagedAsync(creatorId, 1, 10, It.IsAny<CancellationToken>()))
            .ReturnsAsync((new List<DomainEntities.Anticipation> { entity }.AsReadOnly(), 1));

        var result = await _service.GetByCreatorIdPagedAsync(creatorId, 1, 10);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Items.Should().HaveCount(1);
        result.Value.Page.Should().Be(1);
        result.Value.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetByCreatorIdPagedAsync_WithEmptyId_ShouldReturnValidationError()
    {
        var result = await _service.GetByCreatorIdPagedAsync(Guid.Empty);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public async Task GetByCreatorIdPagedAsync_WithInvalidPageSize_ShouldReturnValidationError()
    {
        var result = await _service.GetByCreatorIdPagedAsync(Guid.NewGuid(), 1, 100);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("VALIDATION_ERROR");
    }

    [Fact]
    public async Task ApproveAsync_WhenNotFound_ShouldReturnNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainEntities.Anticipation?)null);

        var result = await _service.ApproveAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task ApproveAsync_WhenFound_ShouldReturnApproved()
    {
        var entity = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);
        _repoMock.Setup(r => r.GetByIdAsync(entity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var result = await _service.ApproveAsync(entity.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("aprovada");
    }

    [Fact]
    public async Task RejectAsync_WhenNotFound_ShouldReturnNotFound()
    {
        _repoMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((DomainEntities.Anticipation?)null);

        var result = await _service.RejectAsync(Guid.NewGuid());

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("NOT_FOUND");
    }

    [Fact]
    public async Task RejectAsync_WhenFound_ShouldReturnRejected()
    {
        var entity = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);
        _repoMock.Setup(r => r.GetByIdAsync(entity.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var result = await _service.RejectAsync(entity.Id);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Status.Should().Be("recusada");
    }

    [Fact]
    public void Simulate_WithValidValue_ShouldReturnSuccess()
    {
        var result = _service.Simulate(2000m);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Taxa.Should().Be(100m);
        result.Value.ValorLiquido.Should().Be(1900m);
    }

    [Fact]
    public void Simulate_WithInvalidValue_ShouldReturnValidationError()
    {
        var result = _service.Simulate(50m);

        result.IsSuccess.Should().BeFalse();
        result.Error!.Code.Should().Be("VALIDATION_ERROR");
    }
}
