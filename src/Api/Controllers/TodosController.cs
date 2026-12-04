using AutoMapper;
using DepsTest.Data;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace DepsTest.Api.Controllers;

[ApiController]
[Route("api/todos")]
public sealed class TodosController(TodoContext db, IMapper mapper, IValidator<CreateTodoRequest> validator) : ControllerBase
{
    [HttpGet]
    public IEnumerable<TodoDto> List() => db.Todos.Select(t => mapper.Map<TodoDto>(t)).ToList();

    [HttpPost]
    public async Task<ActionResult<TodoDto>> Create(CreateTodoRequest request)
    {
        var result = await validator.ValidateAsync(request);
        if (!result.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(result.ToDictionary()));
        }

        var todo = new Todo { Title = request.Title };
        db.Todos.Add(todo);
        await db.SaveChangesAsync();
        return mapper.Map<TodoDto>(todo);
    }
}
