using AutoMapper;
using DepsTest.Data;
using FluentValidation;
using Newtonsoft.Json;
using Semver;

namespace DepsTest.Api;

public sealed record CreateTodoRequest(string Title);

public sealed record TodoDto(int Id, string Title, bool Done);

public sealed class CreateTodoRequestValidator : AbstractValidator<CreateTodoRequest>
{
    public CreateTodoRequestValidator()
    {
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
    }
}

public sealed class TodoProfile : Profile
{
    public TodoProfile()
    {
        CreateMap<Todo, TodoDto>();
    }
}

public static class VersionInfo
{
    private static readonly SemVersion Version = SemVersion.Parse("1.2.0", SemVersionStyles.Strict);

    public static string Current => Version.ToString();

    public static int Major => Version.Major;
}

public static class JsonExtensions
{
    // Newtonsoft.Json is used directly for a legacy export format.
    public static string ToLegacyJson(this TodoDto dto) => JsonConvert.SerializeObject(dto);
}
