using AllPhi.ProjectManager.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace AllPhi.ProjectManager.UnitTests.Common;

/// <summary>
/// Provides an isolated <see cref="ApplicationDbContext"/> backed by a real SQLite
/// <c>:memory:</c> database. Use this for handler tests that touch <c>Where</c>, <c>GroupBy</c>,
/// joins, or projections, so that an expression SQLite cannot translate fails the test instead of
/// silently surviving to runtime. The pre-existing <c>Mock&lt;DbSet&lt;T&gt;&gt;</c> tests are
/// retained for pure handler logic; do not migrate them to this fixture.
/// </summary>
/// <remarks>
/// Each instance opens its own connection, so the database (including seed data applied via
/// <c>HasData</c>) is unique to this instance and is discarded on <see cref="Dispose"/>.
/// </remarks>
public sealed class SqliteContextFixture : IDisposable
{
    private readonly SqliteConnection _connection;

    /// <summary>
    /// Gets the database context backed by the in-memory SQLite connection.
    /// </summary>
    public ApplicationDbContext Context { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="SqliteContextFixture"/> class, opening a
    /// fresh in-memory SQLite connection and creating the schema from the current EF model.
    /// </summary>
    public SqliteContextFixture()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
    }

    /// <summary>
    /// Disposes the context and closes the underlying in-memory connection, discarding the
    /// database.
    /// </summary>
    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
