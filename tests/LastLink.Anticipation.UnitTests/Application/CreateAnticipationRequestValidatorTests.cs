using FluentAssertions;
using LastLink.Anticipation.Application.DTOs;
using LastLink.Anticipation.Application.Validators;

namespace LastLink.Anticipation.UnitTests.Application;

public class CreateAnticipationRequestValidatorTests
{
    private readonly CreateAnticipationRequestValidator _validator = new();

    [Fact]
    public void Should_HaveError_When_CreatorId_IsEmpty()
    {
        var request = new CreateAnticipationRequest(Guid.Empty, 500m, DateTime.UtcNow);
        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "CreatorId");
    }

    [Fact]
    public void Should_HaveError_When_ValorSolicitado_IsLessThanMinimum()
    {
        var request = new CreateAnticipationRequest(Guid.NewGuid(), 50m, DateTime.UtcNow);
        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ValorSolicitado");
    }

    [Fact]
    public void Should_HaveError_When_ValorSolicitado_IsExactlyMinimum()
    {
        var request = new CreateAnticipationRequest(Guid.NewGuid(), 100m, DateTime.UtcNow);
        var result = _validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "ValorSolicitado");
    }

    [Fact]
    public void Should_Pass_When_AllFieldsValid()
    {
        var request = new CreateAnticipationRequest(Guid.NewGuid(), 500m, DateTime.UtcNow);
        var result = _validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Should_Pass_When_ValorSolicitado_IsJustAboveMinimum()
    {
        var request = new CreateAnticipationRequest(Guid.NewGuid(), 100.01m, DateTime.UtcNow);
        var result = _validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}
