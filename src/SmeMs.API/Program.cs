using MediatR;
using Microsoft.EntityFrameworkCore;
using SmeMs.Application.Interfaces;
using SmeMs.Infrastructure;
using SmeMs.Infrastructure.Persistence;
using SmeMs.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── Services ──────────────────────────────
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(
        typeof(SmeMs.Application.Commands.Products.CreateProductCommand).Assembly
    ));

// Database
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(
        builder.Configuration.GetConnectionString("Default")));

// Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ── Pipeline ──────────────────────────────
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();
app.Run();