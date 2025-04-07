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
using System.Text.Json;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

        // Add services to the container.
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Sortie.Application.Usecases.UpdateSortieCommandHandler).Assembly));

        builder.Services.AddApplicationServices();

        builder.Services.AddInfrastructureServices(builder.Configuration);

        builder.Services.AddAutoMapper(Assembly.GetExecutingAssembly());

        builder.Services.AddControllers();


        builder.Services.AddLogging(builder =>
        builder.AddConsole()
           .AddDebug()
           .SetMinimumLevel(LogLevel.Debug));

        builder.Services.AddDbContext<Sortie.Infrastructure.Persistence.Entities.M1i2425DbContext>(options =>
            options.UseSqlServer(connectionString)
                   .LogTo(Console.WriteLine, LogLevel.Error));

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        // Configure JWT authentication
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
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:SecretKey"]))
                };
            });

        // Configuration des politiques d'autorisation
        builder.Services.AddAuthorization(options =>
        {
            options.AddPolicy("RequireUtilisateurRole", policy => 
                policy.RequireRole("Utilisateur"));
            
            options.AddPolicy("RequireModerateurRole", policy => 
                policy.RequireRole("Moderateur"));
            
            options.AddPolicy("RequireOrganisateurRole", policy => 
                policy.RequireRole("Administrateur"));
            
        });

        var app = builder.Build();

        if (app.Environment.IsProduction())
        {
            app.UseExceptionHandler("/Home/Error");  // Redirige vers une page d'erreur en production
            app.UseHsts();
        }

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.UseDeveloperExceptionPage();
        }

        app.UseHttpsRedirection();

        app.UseRouting();


        app.UseCors(opt => opt.AllowAnyOrigin()
                              .AllowAnyMethod()
                              .AllowAnyHeader());


        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}