using FluentValidation;
using Microsoft.OpenApi.Models;
using LexisNexis.Task.Tracker.Application.Features.Tasks.Commands.CreateTask;
using LexisNexis.TaskTracker.Infrastructure;
using LexisNexis.TaskTracker.Infrastructure.Persistence;
using LexisNexis.Tasks.Tracker.Api.Middleware;
using Microsoft.AspNetCore.HttpLogging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Name        = "x-api-key",
        Type        = SecuritySchemeType.ApiKey,
        In          = ParameterLocation.Header,
        Description = "Enter your API key in the field below."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id   = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });
});

// HTTP request logging
builder.Services.AddHttpLogging(logging =>
{
    logging.LoggingFields = HttpLoggingFields.RequestPropertiesAndHeaders
                          | HttpLoggingFields.ResponseStatusCode;
});

// CORS – allow local SPA origin
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpa", policy =>
        policy.WithOrigins(
                builder.Configuration["Cors:SpaOrigin"] ?? "http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Infrastructure (EF Core InMemory + Repository)
builder.Services.AddInfrastructure();

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateTaskCommandHandler).Assembly));

// AutoMapper
builder.Services.AddAutoMapper(cfg =>
    cfg.AddMaps(typeof(CreateTaskCommandHandler).Assembly));

// FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(CreateTaskCommandHandler).Assembly);

var app = builder.Build();

// Seed example records on startup
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<TaskTrackerDbContext>();
    await DbSeeder.SeedAsync(dbContext);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseExceptionHandler();
app.UseMiddleware<ApiKeyMiddleware>();
app.UseCors("AllowSpa");
app.UseHttpLogging();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
