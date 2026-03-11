using FluentAssertions;
using LastLink.Anticipation.Domain.Enums;
using LastLink.Anticipation.Domain.Exceptions;
using DomainEntities = LastLink.Anticipation.Domain.Entities;

namespace LastLink.Anticipation.UnitTests.Domain;

public class AnticipationTests
{
    [Fact]
    public void Create_WithValidData_ShouldCalculateFeeAndSetPendingStatus()
    {
        var creatorId = Guid.NewGuid();
        var valor = 1000m;

        var anticipation = DomainEntities.Anticipation.Create(creatorId, valor, DateTime.UtcNow);

        anticipation.ValorSolicitado.Should().Be(1000m);
        anticipation.Taxa.Should().Be(50m);
        anticipation.ValorLiquido.Should().Be(950m);
        anticipation.Status.Should().Be(AnticipationStatus.Pendente);
        anticipation.CreatorId.Should().Be(creatorId);
        anticipation.Id.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(50)]
    [InlineData(0)]
    [InlineData(-10)]
    public void Create_WithValueLessOrEqualToMinimum_ShouldThrowDomainException(decimal valor)
    {
        var act = () => DomainEntities.Anticipation.Create(Guid.NewGuid(), valor, DateTime.UtcNow);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_WithEmptyCreatorId_ShouldThrowDomainException()
    {
        var act = () => DomainEntities.Anticipation.Create(Guid.Empty, 500m, DateTime.UtcNow);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_ShouldApplyFivePercentFee()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 200m, DateTime.UtcNow);

        anticipation.Taxa.Should().Be(10m);
        anticipation.ValorLiquido.Should().Be(190m);
    }

    [Fact]
    public void Approve_WhenPending_ShouldChangeStatusToAprovada()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);

        anticipation.Approve();

        anticipation.Status.Should().Be(AnticipationStatus.Aprovada);
        anticipation.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Approve_WhenAlreadyApproved_ShouldThrowDomainException()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);
        anticipation.Approve();

        var act = () => anticipation.Approve();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Approve_WhenRejected_ShouldThrowDomainException()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);
        anticipation.Reject();

        var act = () => anticipation.Approve();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reject_WhenPending_ShouldChangeStatusToRecusada()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);

        anticipation.Reject();

        anticipation.Status.Should().Be(AnticipationStatus.Recusada);
        anticipation.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void Reject_WhenAlreadyRejected_ShouldThrowDomainException()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);
        anticipation.Reject();

        var act = () => anticipation.Reject();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Reject_WhenApproved_ShouldThrowDomainException()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 500m, DateTime.UtcNow);
        anticipation.Approve();

        var act = () => anticipation.Reject();

        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Simulate_WithValidValue_ShouldReturnCorrectFeeAndNetValue()
    {
        var (taxa, valorLiquido) = DomainEntities.Anticipation.Simulate(2000m);

        taxa.Should().Be(100m);
        valorLiquido.Should().Be(1900m);
    }

    [Fact]
    public void Simulate_WithInvalidValue_ShouldThrowDomainException()
    {
        var act = () => DomainEntities.Anticipation.Simulate(50m);
        act.Should().Throw<DomainException>();
    }

    [Fact]
    public void Create_ShouldRoundFeeToTwoDecimals()
    {
        var anticipation = DomainEntities.Anticipation.Create(Guid.NewGuid(), 333.33m, DateTime.UtcNow);

        anticipation.Taxa.Should().Be(16.67m);
        anticipation.ValorLiquido.Should().Be(316.66m);
    }
}
