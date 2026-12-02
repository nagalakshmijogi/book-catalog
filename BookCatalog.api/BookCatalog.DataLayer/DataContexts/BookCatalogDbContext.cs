using BookCatalog.Common.Models.DataModels;
using Microsoft.EntityFrameworkCore;

namespace BookCatalog.DataLayer.DataContext
{
    public class BookCatalogDbContext : DbContext
    {
        public BookCatalogDbContext(DbContextOptions<BookCatalogDbContext> options)
            : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
    }
}