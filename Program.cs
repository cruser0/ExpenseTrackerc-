using DotNetEnv;
using ExpenseTrackerC_.Contexts;
using ExpenseTrackerC_.Controllers;
using ExpenseTrackerC_.Mapping;
using ExpenseTrackerC_.Services;
using ExpenseTrackerC_.Services.Implementable;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerC_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            Env.Load();

            string connection = builder.Configuration.GetConnectionString("Supabase")!;

            connection = connection.Replace(Constants.ConnectionStringPlaceHolders.Host, Environment.GetEnvironmentVariable(Constants.EnvVariables.Host))
                     .Replace(Constants.ConnectionStringPlaceHolders.Port, Environment.GetEnvironmentVariable(Constants.EnvVariables.Port))
                     .Replace(Constants.ConnectionStringPlaceHolders.Database, Environment.GetEnvironmentVariable(Constants.EnvVariables.Database))
                     .Replace(Constants.ConnectionStringPlaceHolders.Username, Environment.GetEnvironmentVariable(Constants.EnvVariables.Username))
                     .Replace(Constants.ConnectionStringPlaceHolders.Password, Environment.GetEnvironmentVariable(Constants.EnvVariables.Password));
            
            builder.Services.AddScoped<IUserService, UserService>();
            builder.Services.AddAuthorization();
            builder.Services.AddScoped<UserController>();
            builder.Services.AddControllers();
            builder.Services.AddSwaggerGen();
            builder.Services.AddAutoMapper(x => x.AddProfile<MainProfile>());
            builder.Services.AddDbContext<MainContext>(options =>
                options.UseNpgsql(connection));

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.RoutePrefix = string.Empty; // serve UI at "/"
                    options.SwaggerEndpoint("/swagger/v1/swagger.json", "ExpenseTracker API v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}