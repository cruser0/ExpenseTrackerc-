using DotNetEnv;
using ExpenseTrackerC_.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ExpenseTrackerC_.Contexts
{
    // Used ONLY by `dotnet ef` at design time (migrations, database update, etc.).
    // It reads .env directly and builds the DbContext without going through
    // Program.cs / the full DI container, so it can't be broken by unrelated
    // startup issues (missing services, bad DI registrations, etc.).
    public class MainContextFactory : IDesignTimeDbContextFactory<MainContext>
    {
        public MainContext CreateDbContext(string[] args)
        {
            Env.Load();

            var connectionString =
                $"Host={Environment.GetEnvironmentVariable("DB_HOST")};" +
                $"Port={Environment.GetEnvironmentVariable("DB_PORT")};" +
                $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" +
                $"Username={Environment.GetEnvironmentVariable("DB_USER")};" +
                $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD")};" +
                "SSL Mode=Require;Trust Server Certificate=true";

            var optionsBuilder = new DbContextOptionsBuilder<MainContext>();
            optionsBuilder.UseNpgsql(connectionString);

            return new MainContext(optionsBuilder.Options);
        }
    }
}