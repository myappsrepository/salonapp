using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SalonApp.Api.Extensions;
using SalonApp.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddValidatedOptions<DatabaseOptions>(DatabaseOptions.SectionName);

builder.Services.AddDbContext<SalonDbContext>((sp, options) =>
{
    var database = sp.GetRequiredService<IOptions<DatabaseOptions>>().Value;
    options
        .UseNpgsql(database.ConnectionString, npgsql => npgsql.CommandTimeout(database.CommandTimeoutSeconds))
        .UseSnakeCaseNamingConvention()
        .EnableSensitiveDataLogging(database.EnableSensitiveDataLogging);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();

