using HexagonalSample.Application.Cqrs.Commands.Categories;
using HexagonalSample.Application.PrimaryPorts.CategoryPorts;
using HexagonalSample.Application.PrimaryPorts.ProductPorts;
using HexagonalSample.Application.UseCases.CategoryUseCases;
using HexagonalSample.Application.UseCases.ProductUseCases;
using HexagonalSample.Persistence.DependencyResolvers;
using HexagonalSample.Application.DependencyResolvers;
using HexagonalSample.Persistence.EFData;
using HexagonalSample.WebApi.Controllers;
using Microsoft.EntityFrameworkCore;
using System.Reflection;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(CreateCategoryCommand).Assembly);
});
builder.Services.AddRepositoryService();
builder.Services.AddDbContextServices();
builder.Services.AddApplicationServices();
builder.Services.AddDbContext<MyContext>(opt => opt.UseSqlServer(builder.Configuration.GetConnectionString("MyConnection")));



builder.Services.AddControllers().AddApplicationPart(typeof(CategoryController).Assembly);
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
