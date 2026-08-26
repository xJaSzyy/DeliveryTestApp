using backend.Contexts;
using backend.Models.City;

namespace backend;

public static class DbInitializer
{
    public static void Initialize(ApplicationDbContext db)
    {
        db.Database.EnsureCreated();

        if (db.Cities.Any())
            return;

        db.Cities.AddRange(
            new City { Name = "Москва" },
            new City { Name = "Санкт-Петербург" },
            new City { Name = "Казань" },
            new City { Name = "Екатеринбург" },
            new City { Name = "Новосибирск" }
        );

        db.SaveChanges();
    }
}