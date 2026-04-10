using MediatR;
using Infrastructure.Persistence.Connections;
using Infrastructure.Persistence.Product;
using Application.Interfaces;
using Application.Features.Product.Commands.CreateProduct;
using Aplicacion.Features.Product.Querys;
using Application.Common.Behaviors;
using FluentValidation;
using Presentation.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();


builder.Services.AddEndpointsApiExplorer();


builder.Services.AddControllers();

builder.Services.AddValidatorsFromAssembly(typeof(CreateProductCommandValidator).Assembly);

builder.Services.AddMediatR(typeof(GetAllProductQuery).Assembly);

builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

builder.Services.Configure<ConnectionDB>(
    builder.Configuration.GetSection("ConnectionStrings"));


builder.Services.AddScoped<IConnectionDB, ConnectionDB>();

//Dapper
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("CorsPolicy");

app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();