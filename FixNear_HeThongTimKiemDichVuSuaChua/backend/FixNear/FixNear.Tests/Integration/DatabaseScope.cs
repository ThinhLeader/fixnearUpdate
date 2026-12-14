using FixNear.Domain.Models.ServiceCatalog;
using FixNear.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using Xunit;

namespace FixNear.Tests.Integration;

public sealed class DatabaseFactAttribute : FactAttribute
{
    public DatabaseFactAttribute()
    {
        if (Environment.GetEnvironmentVariable("FIXNEAR_TEST_DATABASE") != "1")
            Skip = "Opt in with FIXNEAR_TEST_DATABASE=1 to test the configured SQL Server database.";
    }
}

/// <summary>Only inserts uniquely named fixtures, inside a transaction that is always rolled back.</summary>
internal sealed class DatabaseScope : IAsyncDisposable
{
    public FixNearDbContext Db { get; }
    private readonly IDbContextTransaction transaction;
    public string Marker { get; } = $"FixNearTest_{Guid.NewGuid():N}";
    public ServiceCategory ActiveCategory { get; private set; } = null!;
    public Service VisibleService { get; private set; } = null!;
    public Service InactiveService { get; private set; } = null!;
    public Service ServiceInHiddenCategory { get; private set; } = null!;

    private DatabaseScope(FixNearDbContext db, IDbContextTransaction transaction)
    {
        Db = db;
        this.transaction = transaction;
    }

    public static FixNearDbContext CreateContext()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        string? appDirectory = null;
        while (directory != null && appDirectory == null)
        {
            foreach (var candidate in new[] { directory.FullName, Path.Combine(directory.FullName, "FixNear"),
                Path.Combine(directory.FullName, "backend", "FixNear", "FixNear") })
            {
                if (File.Exists(Path.Combine(candidate, "FixNear.csproj"))) { appDirectory = candidate; break; }
            }
            directory = directory.Parent;
        }
        if (appDirectory == null) throw new InvalidOperationException("Cannot locate FixNear appsettings.json.");

        var config = new ConfigurationBuilder().SetBasePath(appDirectory)
            .AddJsonFile("appsettings.json")
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddUserSecrets<FixNearDbContext>(optional: true).AddEnvironmentVariables().Build();
        var raw = Environment.GetEnvironmentVariable("FIXNEAR_TEST_CONNECTION")
            ?? config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection is not configured.");
        var connection = new SqlConnectionStringBuilder(raw) { ConnectTimeout = 5 };
        return new FixNearDbContext(new DbContextOptionsBuilder<FixNearDbContext>()
            .UseSqlServer(connection.ConnectionString, options => options.CommandTimeout(10)).Options);
    }

    public static async Task<DatabaseScope> CreateAsync()
    {
        var db = CreateContext();
        DatabaseScope? scope = null;
        try
        {
            scope = new DatabaseScope(db, await db.Database.BeginTransactionAsync());
            var now = DateTime.UtcNow;
            scope.ActiveCategory = new() { CategoryName = scope.Marker, IsActive = true, CreatedAt = now };
            var hiddenCategory = new ServiceCategory { CategoryName = scope.Marker + "_hidden", IsActive = false, CreatedAt = now };
            scope.VisibleService = new() { Category = scope.ActiveCategory, ServiceName = scope.Marker + "_visible", IsActive = true, CreatedAt = now };
            scope.InactiveService = new() { Category = scope.ActiveCategory, ServiceName = scope.Marker + "_inactive", IsActive = false, CreatedAt = now };
            scope.ServiceInHiddenCategory = new() { Category = hiddenCategory, ServiceName = scope.Marker + "_hidden_category", IsActive = true, CreatedAt = now };
            db.AddRange(scope.VisibleService, scope.InactiveService, scope.ServiceInHiddenCategory);
            await db.SaveChangesAsync();
            return scope;
        }
        catch
        {
            if (scope != null) await scope.DisposeAsync();
            else await db.DisposeAsync();
            throw;
        }
    }

    public async ValueTask DisposeAsync()
    {
        try { await transaction.RollbackAsync(); }
        finally { await transaction.DisposeAsync(); await Db.DisposeAsync(); }
    }
}
