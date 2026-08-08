using Microsoft.EntityFrameworkCore;
using WebApplication5.Data;
using WebApplication5.Entities;
using WebApplication5.Models;
using WebApplication5.Repository.Abstract;

namespace WebApplication5.Repository.Concrete
{
    public class BookRepository : IBookRepository
    {
        private readonly BookContext _context;

        public BookRepository(BookContext context)
        {
            _context = context;
        }

        public async Task<List<Book>> GetAllAsync()
        {
            return await _context.Books.ToListAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
            return await _context.Books.FindAsync(id);
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            await _context.Books.AddAsync(book);
            await _context.SaveChangesAsync();
            return book;
        }

        public async Task UpdateBookAsync(Book book)
        {
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBookAsync(Book book)
        {
            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
        public async Task<bool> SaveChangesAsync()
        {
            return (await _context.SaveChangesAsync()) > 0;
        }
        public async Task<Book?> SearchNameAsync(string name)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.Title.ToLower().Contains(name.ToLower()));
        }

        public async Task<Book?> SearchAuthorAsync(string author)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.Author.ToLower().Contains(author.ToLower()));
        }

        public async Task<Book?> SearchCategoryAsync(string category)
        {
            return await _context.Books
                .FirstOrDefaultAsync(b => b.Category.ToLower().Contains(category.ToLower()));
        }

        public async Task<List<Book>> FilterByCategoryAsync(string category)
        {
            return await _context.Books
                .Where(b => b.Category.ToLower() == category.ToLower())
                .ToListAsync();
        }

        public async Task<List<Book>> FilterByPriceAsync(decimal? min, decimal? max)
        {
            var query = _context.Books.AsQueryable();

            if (min.HasValue) query = query.Where(b => b.Price >= min.Value);
            if (max.HasValue) query = query.Where(b => b.Price <= max.Value);

            return await query.ToListAsync();
        }

        public async Task<List<Book>> FilterByActiveAndStockAsync()
        {
            return await _context.Books
                .Where(b => b.isAvailable && b.Stock > 0)
                .ToListAsync();
        }

        public async Task<List<Book>> FilterByPublishedYearAsync(int year)
        {
            return await _context.Books
                .Where(b => b.PublishedYear == year)
                .ToListAsync();
        }

        public async Task<List<Book>> SortedByPriceAsync()
        {
            return await _context.Books
                .OrderBy(b => b.Price)
                .ToListAsync();
        }
        public Task<Statistics> GetStatisticsAsync()
        {
            var statistics = new Statistics
            {
                TotalBooks = _context.Books.Count(),
                TotalStock = _context.Books.Sum(b => b.Stock),
                AveragePrice = _context.Books.Average(b => b.Price),
                MinPrice = _context.Books.Min(b => b.Price),
                MaxPrice = _context.Books.Max(b => b.Price)
            };
            return Task.FromResult(statistics);
        }
    }

}