using Clinic_System.DbContexts;
using Clinic_System.Entities;
using Clinic_System.Mapping;
using Clinic_System.Repositories.Classes;
using Clinic_System.Repositories.Interfaces;
using Clinic_System.Services.Classes;
using Clinic_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<ClinicDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddAutoMapper(cfg =>
    cfg.AddMaps(typeof(ClinicProfile).Assembly));

builder.Services.AddScoped(typeof(IGenericRepository<,>),typeof(Genericrepository<,>));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerUI();
    app.UseSwagger();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
