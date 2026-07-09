using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SimpleCrud.Automappers;
using SimpleCrud.Models.Context;
using SimpleCrud.Models.Entities;
using SimpleCrud.Models.Requests.Users;
using SimpleCrud.Repositories;
using SimpleCrud.ServiceImpls;
using SimpleCrud.Services;
using SimpleCrud.Validations;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IPostService, PostServiceImpl>();
builder.Services.AddScoped<IUserService, UserServiceImpl>();


//HttpClient for Services
builder.Services.AddHttpClient<IPostService, PostServiceImpl>(c =>
{
    c.BaseAddress = new Uri(builder.Configuration["BaseUrlPost"]);
});

//Database Connection
builder.Services.AddDbContext<StoreContext>(options =>
{
    options.UseMySql(
        builder.Configuration.GetConnectionString("StoreConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("StoreConnection"))
    );
});
var app = builder.Build();

//Repository
builder.Services.AddScoped<IUserRepository<User>, UserRepositoryImpl>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//automappers
builder.Services.AddAutoMapper(typeof(UserMappingProfile));

//Validations
builder.Services.AddScoped<IValidator<UserAddRequest>, UserAddRequestValidator>();
builder.Services.AddScoped<IValidator<UserUpdateRequest>, UserUpdateRequestValidator>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
