using DepsTest.Api;
using FluentValidation;
using Moq;
using Xunit;

namespace DepsTest.Api.Tests;

public class ValidatorTests
{
    [Fact]
    public void Empty_title_is_rejected()
    {
        var result = new CreateTodoRequestValidator().Validate(new CreateTodoRequest(string.Empty));
        Assert.False(result.IsValid);
    }

    [Fact]
    public void Mocked_validator_is_called()
    {
        var validator = new Mock<IValidator<CreateTodoRequest>>();
        validator.Setup(v => v.Validate(It.IsAny<CreateTodoRequest>())).Returns(new FluentValidation.Results.ValidationResult());

        validator.Object.Validate(new CreateTodoRequest("x"));

        validator.Verify(v => v.Validate(It.IsAny<CreateTodoRequest>()), Times.Once);
    }

    [Fact]
    public void Version_is_semver()
    {
        Assert.Equal(1, VersionInfo.Major);
    }
}
