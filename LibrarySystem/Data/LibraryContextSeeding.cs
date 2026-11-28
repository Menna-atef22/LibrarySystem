using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using LibrarySystem.Entities;

namespace LibrarySystem.Data
{
    public static class LibraryContextSeeding
    {
        private static readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public static async Task SeedAsync(ApplicationDbContext dbContext)
        {
            // Authors (each author carries its books in the json file)
            if (!await dbContext.Authors.IgnoreQueryFilters().AnyAsync())
            {
                var authors = await ReadAsync<Author>("Authors.json");

                if (authors is not null)
                {
                    await dbContext.Authors.AddRangeAsync(authors);
                    await dbContext.SaveChangesAsync();
                }
            }

            if (!await dbContext.Borrowers.IgnoreQueryFilters().AnyAsync())
            {
                var borrowers = await ReadAsync<Borrower>("Borrowers.json");

                if (borrowers is not null)
                {
                    await dbContext.Borrowers.AddRangeAsync(borrowers);
                    await dbContext.SaveChangesAsync();
                }
            }
        }

        private static async Task<List<T>?> ReadAsync<T>(string fileName)
        {
            var path = Path.Combine(AppContext.BaseDirectory, "Data", "Seeding", fileName);

            if (!File.Exists(path))
                return null;

            var json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<List<T>>(json, _jsonOptions);
        }
    }
}
