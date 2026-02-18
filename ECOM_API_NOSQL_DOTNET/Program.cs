using ECOM_API_NOSQL_DOTNET.Middlewares;
using ECOM_API_NOSQL_DOTNET.Models;
using ECOM_API_NOSQL_DOTNET.MongoDb.Interface;
using ECOM_API_NOSQL_DOTNET.MongoDb.Repository;
using ECOM_API_NOSQL_DOTNET.Services;
using ECOM_API_NOSQL_DOTNET.Services.Interface;
using ECOM_API_NOSQL_DOTNET.Settings;
using ECOM_API_NOSQL_DOTNET.Validators;
using FluentValidation;
using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<MongoDbConfiguration>(
    builder.Configuration.GetSection("MongoDBConfiguration"));

builder.Services.AddSingleton<IMongoClientFactory, MongoClientFactory>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddControllers();

builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddScoped<IValidator<Product>, ProductValidator>();
builder.Services.AddScoped<IValidator<Customer>, CustomerValidator>();
builder.Services.AddScoped<IValidator<Order>, OrderValidator>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();