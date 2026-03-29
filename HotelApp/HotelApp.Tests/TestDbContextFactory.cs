using HotelApp.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.Sqlite;

public static class TestDbContextFactory
{
    public static AppDbContext CreateContext()
    {
        var connection = new SqliteConnection("DataSource=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        context.Database.EnsureCreated();

        return context;
    }
}
