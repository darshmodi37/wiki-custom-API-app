using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Serilog;
using WikiBackend.Api.Middleware;
using WikiBackend.Application.Abstractions;
using WikiBackend.Application.Services;
using WikiBackend.Infrastructure.Data;
using WikiBackend.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

#pragma warning disable CA1305 // Serilog console sink has no IFormatProvider overload
builder.Host.UseSerilog((ctx, cfg) =>
    cfg.ReadFrom.Configuration(ctx.Configuration)
       .Enrich.FromLogContext()
       .WriteTo.Console());
#pragma warning restore CA1305

builder.Services.AddControllers();

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, _) =>
    {
        document.Info = new()
        {
            Title = "Wiki Backend API",
            Version = "v1",
            Description = "HTTP API for managing wiki entries — create, read, update, delete, and search content.",
            Contact = new() { Name = "Wiki Backend" },
        };
        return Task.CompletedTask;
    });
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<WikiDbContext>(opts =>
    opts.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=wiki.db"));

builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<WikiDbContext>());
builder.Services.AddScoped<IWikiRepository, WikiRepository>();
builder.Services.AddScoped<WikiService>();
builder.Services.AddScoped<IPageRepository, PageRepository>();
builder.Services.AddScoped<IPageShareRepository, PageShareRepository>();
builder.Services.AddScoped<IAppUserRepository, AppUserRepository>();
builder.Services.AddScoped<PageShareService>();

builder.Services.AddValidatorsFromAssemblyContaining<WikiBackend.Application.Validators.CreateWikiEntryRequestValidator>();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<WikiDbContext>();
    await db.Database.EnsureCreatedAsync();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
