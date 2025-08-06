using System.Reflection;
using System.Text.Json.Serialization;
using Sortie.Application;
using Sortie.Infrastructure;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Microsoft.EntityFrameworkCore;
using MediatR;
using Sortie.Application.Services;
using System.Text.Json;
using Microsoft.Extensions.FileProviders;

using System.Security.Claims;


internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        // Configuration initiale
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Sortie.Application.Usecases.UpdateSortieCommandHandler).Assembly));
        builder.Services.AddApplicationServices();
        builder.Services.AddInfrastructureServices(builder.Configuration);
        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());
        builder.Services.AddControllers();

        // Configuration de la journalisation
        builder.Services.AddLogging(builder =>
            builder.AddConsole()
                   .AddDebug()
                   .SetMinimumLevel(LogLevel.Debug));

        // Configuration de la base de données
        builder.Services.AddDbContext<Sortie.Infrastructure.Persistence.Entities.M1i2425DbContext>(options =>
            options.UseSqlServer(connectionString)
                   .LogTo(Console.WriteLine, LogLevel.Error));

        // Configuration Swagger
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddResponseCompression(options => {
            options.EnableForHttps = true;
            options.Providers.Add<BrotliCompressionProvider>();
            options.Providers.Add<GzipCompressionProvider>();
        });

        // Configuration des services
        builder.Services.AddScoped<TokenService>();
        builder.Services.AddScoped<IUtilisateurService, UtilisateurService>();

        // Configuration JWT
        builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = builder.Configuration["Jwt:Issuer"],
                    ValidAudience = builder.Configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"])),
                    RoleClaimType = ClaimTypes.Role
                };
            });

        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("RequireAdministrateur", policy => policy.RequireRole("Administrateur"));
            options.AddPolicy("RequireModerateur", policy => policy.RequireRole("Modérateur"));
            options.AddPolicy("RequireAdminOuModerateur", policy =>
                policy.RequireRole("Administrateur", "Modérateur"));
        });

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {
                builder.AllowAnyOrigin()
                       .AllowAnyMethod()
                       .AllowAnyHeader();
            });
        });

        var app = builder.Build();

        // Vérification des services
        using (var scope = app.Services.CreateScope())
        {
            try
            {
                var tokenService = scope.ServiceProvider.GetRequiredService<TokenService>();
                Console.WriteLine("TokenService est correctement enregistré");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Erreur: {ex.Message}");
            }
        }

        // Configuration de l'environnement
        if (app.Environment.IsProduction())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseDeveloperExceptionPage();
        }

        // Configuration des fichiers statiques - SOLUTION CORRIGEE
        var webRootPath = builder.Environment.WebRootPath;
        if (string.IsNullOrEmpty(webRootPath))
        {
            webRootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
        }

        var uploadsPath = Path.Combine(webRootPath, "uploads");
        if (!Directory.Exists(uploadsPath))
        {
            Directory.CreateDirectory(uploadsPath);
        }

        app.UseStaticFiles(new StaticFileOptions
        {
            FileProvider = new PhysicalFileProvider(
         Path.Combine(builder.Environment.ContentRootPath, "wwwroot", "uploads")),
            RequestPath = "/uploads"
        });
        // Middleware restants
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseCors("AllowAll");

        app.UseCors(opt => opt.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader());



        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}