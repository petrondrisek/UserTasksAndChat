using Scalar.AspNetCore;
using System.IdentityModel.Tokens.Jwt;
using UserTasksAndChat.Common;

DotNetEnv.Env.Load();
JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

var builder = WebApplication.CreateBuilder(args);

// FileStorageService configuration
builder.AddFileStorageConfiguration(); 

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCorsServices();

// Exceptions
builder.Services.AddExceptionsServices();

// Fluent Validation
builder.Services.AddFluentValidationServices();

// MediatR
builder.Services.AddMediatRServices();

// Add authentication and authorization
builder.Services.AddJwtServices();
builder.Services.AddAuthorizationServices();

// Database
builder.Services.AddDatabaseServices();

// Register SignalR
builder.Services.AddSignalRServices();

// Scoped
builder.Services.AddScopedServices();

// Find all endpoints
builder.Services.AddEndpoints(typeof(Program).Assembly);

var app = builder.Build();
app.UseExceptionHandler();

// Cors
app.UseCors("AllowAngularApp");

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

// Controllers and SignalR hubs
app.AddControllersConfiguration();
app.AddHubsConfiguration();

app.Run();
