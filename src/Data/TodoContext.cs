using Dapper;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DepsTest.Data;

public sealed class Todo
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool Done { get; set; }
}

public sealed class TodoContext(DbContextOptions<TodoContext> options) : DbContext(options)
{
    public DbSet<Todo> Todos => Set<Todo>();
}

public sealed class TodoReport(string connectionString)
{
    // Dapper for a read-only report query.
    public int CountOpen()
    {
        using var connection = new SqliteConnection(connectionString);
        return connection.ExecuteScalar<int>("SELECT COUNT(*) FROM Todos WHERE Done = 0");
    }
}

public static class DataServiceCollectionExtensions
{
    public static IServiceCollection AddTodoData(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<TodoContext>(o => o.UseSqlite(connectionString));
        services.AddSingleton(new TodoReport(connectionString));
        return services;
    }
}
