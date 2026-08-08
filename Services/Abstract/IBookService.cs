using WebApplication5.Entities;
using WebApplication5.Models;
namespace WebApplication5.Services.Abstract
{
    public interface IBookService
    {
        Task<List<Book>> GetAllAsync();
        Task<Book?> GetByIdAsync(int id);
        Task<Book> AddBookAsync(Book book);
        Task UpdateBookAsync(Book book);
        Task DeleteBookAsync(Book book);
        Task<Book?> SearchNameAsync(string name);
        Task<Book?> SearchAuthorAsync(string author);
        Task<Book?> SearchCategoryAsync(string category);
        Task<List<Book>> FilterByCategoryAsync(string category);
        Task<List<Book>> FilterByPriceAsync(decimal? min, decimal? max);
        Task<List<Book>> FilterByActiveAndStockAsync();
        Task<List<Book>> FilterByPublishedYearAsync(int year);
        Task<List<Book>> SortedByPriceAsync();
        Task<Statistics> GetStatisticsAsync();
    }
}
