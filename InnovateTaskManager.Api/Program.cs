using System;
using System.Collections.Generic;
using System.Text;
using Api.Application.Interfaces;
using Api.Application.Security;
using Api.Application.Services;
using Api.Data;
using Api.Data.Repositories;
using Api.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(ConfigureSwagger);

string? connectionString = builder.Configuration.GetConnectionString("Default");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("Connection string 'Default' is not configured.");
}

builder.Services.AddDbContext<AppDbContext>(ConfigureDbContext);

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();
builder.Services.AddScoped<IProcessRepository, ProcessRepository>();

builder.Services.AddScoped<IPasswordService, PasswordService>();
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();

builder.Services.AddScoped<IPriorityService, PriorityService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IProcessService, ProcessService>();

IConfigurationSection jwtSection = builder.Configuration.GetSection("Jwt");
string? issuer = jwtSection["Issuer"];
string? audience = jwtSection["Audience"];
string? key = jwtSection["Key"];

if (string.IsNullOrWhiteSpace(issuer) ||
    string.IsNullOrWhiteSpace(audience) ||
    string.IsNullOrWhiteSpace(key))
{
    throw new InvalidOperationException("Jwt settings are not configured (Issuer/Audience/Key).");
}

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(ConfigureJwtBearer);

builder.Services.AddAuthorization();

WebApplication app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseApiExceptionHandling();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

void ConfigureDbContext(DbContextOptionsBuilder options)
{
    options.UseSqlServer(connectionString);
}

void ConfigureJwtBearer(JwtBearerOptions options)
{
    options.MapInboundClaims = false;

    TokenValidationParameters parameters = new TokenValidationParameters();
    parameters.ValidateIssuer = true;
    parameters.ValidIssuer = issuer;

    parameters.ValidateAudience = true;
    parameters.ValidAudience = audience;

    parameters.ValidateIssuerSigningKey = true;
    parameters.IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

    parameters.ValidateLifetime = true;
    parameters.ClockSkew = TimeSpan.FromSeconds(30);

    options.TokenValidationParameters = parameters;
}

void ConfigureSwagger(SwaggerGenOptions options)
{
    OpenApiSecurityScheme bearerScheme = new OpenApiSecurityScheme();
    bearerScheme.Description = "Enter JWT token in format: Bearer {token}";
    bearerScheme.Name = "Authorization";
    bearerScheme.In = ParameterLocation.Header;
    bearerScheme.Type = SecuritySchemeType.Http;
    bearerScheme.Scheme = "bearer";
    bearerScheme.BearerFormat = "JWT";

    options.AddSecurityDefinition("Bearer", bearerScheme);

    OpenApiSecurityScheme schemeReference = new OpenApiSecurityScheme();
    schemeReference.Reference = new OpenApiReference();
    schemeReference.Reference.Type = ReferenceType.SecurityScheme;
    schemeReference.Reference.Id = "Bearer";

    OpenApiSecurityRequirement requirement = new OpenApiSecurityRequirement();
    requirement.Add(schemeReference, new List<string>());

    options.AddSecurityRequirement(requirement);
}