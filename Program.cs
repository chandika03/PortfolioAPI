using Microsoft.EntityFrameworkCore;
using portfolioAPI.Models;
using portfolioAPI.Repositories.GenericRepositories;
using portfolioAPI.Repositories.SpecificRepositories.ReferenceSpecificRepositories;
using portfolioAPI.Utilities;

var builder = WebApplication.CreateBuilder(args);
string connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

//Register the DbContext for dependency injection
builder.Services.AddDbContext<PortfolioContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IGenericRepositories, GenericRepositories>();
builder.Services.AddScoped<IReferenceSpecificRepositories, ReferenceSpecificRepositories>();
builder.Services.AddAutoMapper(typeof(MappingProfile));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
