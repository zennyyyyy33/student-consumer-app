using ASPNETCore_DB.Data;
using ASPNETCore_DB.Interfaces;
using ASPNETCore_DB.Models;

namespace ASPNETCore_DB.Repositories
{
    public class DBInitializerRepo : IDBInitializer
    {
        public void Initialize(SQLiteDBContext context)
        {
            // context.Database.EnsureCreated(); // Not used with Migrations

            // Seed Students
            if (!context.Students.Any())
            {
                var students = new Student[]
                {
                    new Student { StudentNumber = "2021000001", FirstName = "Alexander", Surname = "May", EnrollmentDate = DateTime.Parse("2021-02-03"), Photo = "DefaultPic.png", Email = "alexander@example.com" },
                    new Student { StudentNumber = "2012000002", FirstName = "Meredith", Surname = "Alonso", EnrollmentDate = DateTime.Parse("2021-02-01"), Photo = "DefaultPic.png", Email = "meredith@example.com" },
                    new Student { StudentNumber = "2021000003", FirstName = "Arturo", Surname = "Anand", EnrollmentDate = DateTime.Parse("2021-02-04"), Photo = "DefaultPic.png", Email = "arturo@example.com" }
                };

                context.Students.AddRange(students);
                context.SaveChanges();
            }

            // Seed Consumers
            if (!context.Consumers.Any())
            {
                var consumers = new Consumer[]
                {
                    new Consumer { FullName = "Sarah Johnson", PhoneNumber = "+1234567890", Email = "sarah@example.com", Address = "123 Main St", ImagePath = "DefaultPic.png" },
                    new Consumer { FullName = "David Lee", PhoneNumber = "+1987654321", Email = "david@example.com", Address = "456 Market Rd", ImagePath = "DefaultPic.png" }
                };

                context.Consumers.AddRange(consumers);
                context.SaveChanges();
            }

            // ✅ Seed Products
            // ✅ Seed Products
            if (!context.Products.Any())
            {
                var products = new Product[]
                {
        new Product { Name = "Wireless Headphones", Description = "Bluetooth noise-cancelling headphones", Price = 99.99m, ImagePath = "headphone.jpg" },
        new Product { Name = "Smartwatch", Description = "Fitness tracker with heart rate monitor", Price = 149.50m, ImagePath = "watch.jpg" },
        new Product { Name = "USB-C Charger", Description = "Fast charger 65W for laptops", Price = 29.95m, ImagePath = "cable.jpg" }
                };

                context.Products.AddRange(products);
                context.SaveChanges();
            }

        }
    }
}
