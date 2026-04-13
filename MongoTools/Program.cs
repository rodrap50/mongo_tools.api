using MongoTools.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi(); // .NET 10 built-in OpenAPI support

builder.Services.AddSingleton<ITaskStore, TaskStore>();
builder.Services.AddSingleton<IMongoClientFactory, MongoClientFactory>();
builder.Services.AddSingleton<IFileService, FileService>();
builder.Services.AddSingleton<IMongoBackupService, MongoBackupService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // Scalar for API docs
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();