using Microsoft.EntityFrameworkCore;
using WebApplication5.Entities;
using WebApplication5.Models;
namespace WebApplication5.Data
{
    public class BookContext : DbContext
    {
        public BookContext(DbContextOptions<BookContext> options) : base(options)
        {
        }

        public DbSet<Book> Books { get; set; }
        
    }
}
