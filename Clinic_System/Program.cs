using Clinic_System.DbContexts;
using Clinic_System.Mapping;
using Clinic_System.Repositories.Classes;
using Clinic_System.Repositories.Interfaces;
using Clinic_System.Services.Classes;
using Clinic_System.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Clinic_Management_System.Data;
using Clinic_System.Services.Intarfaces;
using Clinic_System.Handlers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.AddDbContext<ClinicDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IDoctorService, DoctorService>();
builder.Services.AddScoped<IPatientService, PatientService>();

builder.Services.AddAutoMapper(cfg =>
    cfg.AddMaps(typeof(ClinicProfile).Assembly));

builder.Services.AddScoped(
    typeof(IGenericRepository<,>),
    typeof(Genericrepository<,>));

var app = builder.Build();

app.UseExceptionHandler();
// Data Seeding
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;

    var dbContext = services.GetRequiredService<ClinicDbContext>();

    var logger = services.GetRequiredService<ILogger<Program>>();

    var folderPath = Path.Combine(
        app.Environment.ContentRootPath,
        "DataSeeding");

    await ClinicSeed.SeedAsync(
        dbContext,
        folderPath,
        logger);
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    app.MapGet("/", () =>
        Results.Redirect("/swagger"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
