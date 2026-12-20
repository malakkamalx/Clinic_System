
using Clinic_System.DbContexts;
using Clinic_System.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text.Json;


namespace Clinic_Management_System.Data
{
    public static class ClinicSeed
    {
        public static async Task SeedAsync(ClinicDbContext context, string folderPath, ILogger logger, CancellationToken ct = default)
        {
            //Seed Clinlics
            if (!await context.Clinics.AnyAsync(ct))
            {
                var clinics = LoadFromJson<Clinic>(folderPath, "clinics.json");
                context.Clinics.AddRange(clinics);
                await context.SaveChangesAsync(ct);
                logger.LogInformation($"Seeded {clinics.Count} Clinics");
            }

            //Doctor Seeding
            if (!await context.Doctors.AnyAsync(ct))
            {
                var doctors = LoadFromJson<Doctor>(folderPath, "Doctors.json");
                context.Doctors.AddRange(doctors);
                await context.SaveChangesAsync(ct);
                logger.LogInformation($"Seeded {doctors.Count} doctors");
            }

            //Patient Seeding
            if (!await context.Patients.AnyAsync(ct))
            {
                var Patients = LoadFromJson<Patient>(folderPath, "Patients.json");
                context.Patients.AddRange(Patients);
                await context.SaveChangesAsync(ct);
                logger.LogInformation($"Seeded {Patients.Count} doctors");
            }
        }

        private static List<T> LoadFromJson<T>(string folderPath, string FileName)
        {
            var filePath=Path.Combine(folderPath, FileName);
            var json=File.ReadAllText(filePath);
            var option = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            return JsonSerializer.Deserialize<List<T>>(json, option)?? new List<T>();
        }
    }
}
