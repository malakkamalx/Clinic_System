
using Clinic_Management_System.DbContexts;
using Clinic_Management_System.Entities;
using Clinic_System.DbContexts;
using Clinic_System.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace Clinic_Management_System.Data
{
    public static class ClinicSeed
    {
        public static async Task SeedAsync(ClinicDbContext context)
        {
            // Check if data already exists
            if (await context.Clinics.AnyAsync())
                return;

            // Get JSON file path
            var filePath = Path.Combine(
                AppContext.BaseDirectory,
                "Data",
                "clinics.json");

            // Read JSON file
            var jsonData = await File.ReadAllTextAsync(filePath);

            // Deserialize JSON
            var clinics = JsonSerializer.Deserialize<List<Clinic>>(
                jsonData,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

            if (clinics == null || clinics.Count == 0)
                return;

            // Add data to database
            await context.Clinics.AddRangeAsync(clinics);

            await context.SaveChangesAsync();
        }
    }
}
