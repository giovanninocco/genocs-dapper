using Genocs.DapperDemo.Domain.Data;
using Genocs.DapperDemo.Domain.Data.Maps;
using Genocs.DapperDemo.Domain.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Register Dapper custom type handlers (Maps) for the invoice system
DapperMapRegistry.RegisterMaps();

// Add services to the container.
builder.Services.AddSingleton<DapperContext>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();

builder.Services.AddControllers();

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
