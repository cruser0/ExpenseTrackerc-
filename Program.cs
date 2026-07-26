using DotNetEnv;
using ExpenseTrackerC_.Auth;
using ExpenseTrackerC_.Contexts;
using ExpenseTrackerC_.ContextResolution;
using ExpenseTrackerC_.Mapping;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace ExpenseTrackerC_
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Loads variables from .env into the process's environment variables.
            // Looks for .env in the current working directory (project root when
            // running via `dotnet run`).
            Env.Load();

            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            // AutoMapper 15+ requires a config action as the first param (used for licensing).
            // Free for individuals/companies under $5M annual revenue — get a free key at
            // https://automapper.io if you want to silence the log warning.
            builder.Services.AddAutoMapper(cfg => cfg.AddProfile<MainProfile>());
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.ParameterLocation.Header,
                    Description = "Paste the Supabase access_token here (no 'Bearer ' prefix needed - Swagger adds it)."
                });

                // OpenAPI.NET v2 removed OpenApiSecurityScheme.Reference - security
                // requirements are now built via a document-aware reference type,
                // and AddSecurityRequirement takes a delegate that receives that document.
                options.AddSecurityRequirement(document => new Microsoft.OpenApi.OpenApiSecurityRequirement
                {
                    [new Microsoft.OpenApi.OpenApiSecuritySchemeReference("Bearer", document)] = []
                });
            });

            var connectionString =
                $"Host={Environment.GetEnvironmentVariable("DB_HOST")};" +
                $"Port={Environment.GetEnvironmentVariable("DB_PORT")};" +
                $"Database={Environment.GetEnvironmentVariable("DB_NAME")};" +
                $"Username={Environment.GetEnvironmentVariable("DB_USER")};" +
                $"Password={Environment.GetEnvironmentVariable("DB_PASSWORD")};" +
                "SSL Mode=Require;Trust Server Certificate=true";

            builder.Services.AddDbContext<MainContext>(options =>
                options.UseNpgsql(connectionString));

            // --- Auth ---
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddMemoryCache();
            builder.Services.AddHttpClient<SupabaseJwksProvider>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<IActiveContextAccessor, ActiveContextAccessor>();

            builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer();

            builder.Services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
                .Configure<SupabaseJwksProvider>((options, jwks) =>
                {
                    var supabaseUrl = Environment.GetEnvironmentVariable("SUPABASE_URL")
                        ?? throw new InvalidOperationException("SUPABASE_URL is not set.");

                    options.RequireHttpsMetadata = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidIssuer = $"{supabaseUrl}/auth/v1",

                        ValidateAudience = true,
                        ValidAudience = "authenticated",

                        ValidateLifetime = true,

                        // Blocking call is fine here: SupabaseJwksProvider caches the
                        // result for 10 minutes, so this only actually awaits on a
                        // cache miss, not on every request.
                        IssuerSigningKeyResolver = (token, securityToken, kid, parameters) =>
                            jwks.GetSigningKeysAsync().GetAwaiter().GetResult(),
                    };
                });

            builder.Services.AddAuthorization();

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

            app.UseAuthentication();
            app.UseUserProvisioning();
            app.UseAuthorization();

            app.MapControllers();

            app.Run();
        }
    }
}
