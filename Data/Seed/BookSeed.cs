using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Library.Data.Entities;

namespace Library.Data.Seed
{
    public class BookSeed
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            var context = new ApplicationDbContext(serviceProvider.GetRequiredService<DbContextOptions<ApplicationDbContext>>());
            //Looks for any paintings. If no found, seeds the table.
            if (!context.Books.Any())
            {
                context.Books.AddRange(
                    new Book
                    {
                        Name = "Мона Лиза",
                        Author = "Леонардо да Винчи",
                        Publisher = "Леонардо да Винчи", 
                    },
                    new Book
                    {
                        Name = "Клод Моне",
                        Author = "Картината в Живерни",
                        Publisher = "Леонардо да Винчи",
                    },
                    new Book
                    {
                        Name = "Пабло Пикасо",
                        Author = "Момиче пред огледалото",
                        Publisher = "Леонардо да Винчи",
                    }
                );
                context.SaveChanges();
            }
        }

    }
}
