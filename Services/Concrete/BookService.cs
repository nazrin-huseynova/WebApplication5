using WebApplication5.Entities;
using WebApplication5.Models;
using WebApplication5.Repository.Abstract;
using WebApplication5.Services.Abstract;

namespace WebApplication5.Services.Concrete
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<List<Book>> GetAllAsync()
        {
   
            return await _bookRepository.GetAllAsync();
        }

        public async Task<Book?> GetByIdAsync(int id)
        {
          
            return await _bookRepository.GetByIdAsync(id);
        }

        public async Task<Book> AddBookAsync(Book book)
        {
            return await _bookRepository.AddBookAsync(book);
        }

        public async Task UpdateBookAsync(Book book)
        {
            await _bookRepository.UpdateBookAsync(book);
        }

        public async Task DeleteBookAsync(Book book)
        {
            await _bookRepository.DeleteBookAsync(book);
        }

        public async Task<Book?> SearchNameAsync(string name)
        {
            return await _bookRepository.SearchNameAsync(name);
        }

        public async Task<Book?> SearchAuthorAsync(string author)
        {
            return await _bookRepository.SearchAuthorAsync(author);
        }

        public async Task<Book?> SearchCategoryAsync(string category)
        {
            return await _bookRepository.SearchCategoryAsync(category);
        }

        public async Task<List<Book>> FilterByCategoryAsync(string category)
        {
            return await _bookRepository.FilterByCategoryAsync(category);
        }

        public async Task<List<Book>> FilterByPriceAsync(decimal? min, decimal? max)
        {
            return await _bookRepository.FilterByPriceAsync(min, max);
        }

        public async Task<List<Book>> FilterByActiveAndStockAsync()
        {
            return await _bookRepository.FilterByActiveAndStockAsync();
        }

        public async Task<List<Book>> FilterByPublishedYearAsync(int year)
        {
            return await _bookRepository.FilterByPublishedYearAsync(year);
        }

        public async Task<List<Book>> SortedByPriceAsync()
        {
            return await _bookRepository.SortedByPriceAsync();
        }
        public Task<Statistics> GetStatisticsAsync()
        {
            return _bookRepository.GetStatisticsAsync();
        }
    }
}