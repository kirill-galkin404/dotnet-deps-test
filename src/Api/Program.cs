using DepsTest.Api;
using DepsTest.Data;
using FluentValidation;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<AutoMapper.IMapper>(new AutoMapper.MapperConfiguration(c => c.AddProfile<TodoProfile>()).CreateMapper());
builder.Services.AddScoped<IValidator<CreateTodoRequest>, CreateTodoRequestValidator>();
builder.Services.AddTodoData(builder.Configuration.GetConnectionString("Todos") ?? "Data Source=todos.db");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();
app.UseDefaultFiles();
app.UseStaticFiles();
app.MapControllers();
app.MapGet("/version", () => new { semver = VersionInfo.Current }).WithOpenApi();

app.Run();

public partial class Program
{
}
