using Microsoft.EntityFrameworkCore;
using System;
using Rev.Repositories;
using Rev.Models;
using Azure.Identity;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Configuration.AddAzureKeyVault(
    new Uri(builder.Configuration["KeyVaultUri"]),
    new DefaultAzureCredential()
);

Console.WriteLine("Loaded from Key Vault: " + builder.Configuration["docstore01"]);
Console.WriteLine("Loaded from Key Vault app insight: " + builder.Configuration["AppInsightsConnectionString"]);

builder.Services.AddApplicationInsightsTelemetry(options =>
{
    options.ConnectionString = builder.Configuration["AppInsightsConnectionString"];
});


builder.Services.AddDbContext<BookContext>(options =>
    options.UseSqlServer(builder.Configuration["DbConnection"])
);

builder.Services.AddScoped<IBookRepository, BookRepository>();



// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
