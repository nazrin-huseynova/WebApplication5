using Microsoft.AspNetCore.Mvc;
using WebApplication5.DTOs;
using WebApplication5.Models;
using WebApplication5.Services.Abstract;

namespace WebApplication5.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {

        
        [HttpGet]
        public async Task<ActionResult<List<Book>>> GetAll()
        {
            var books = await _bookService.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Book>> GetById(int id)
        {
            var book = await _bookService.GetByIdAsync(id);
            if (book == null)
            {
                return NotFound();
            }
            return Ok(book);
        }
        private readonly IBookService _bookService; 

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }
        [HttpPost]
        public ActionResult<Book> AddBook([FromBody] BookAddDto bookAddDto)
        {
           
            var newBook = new Book
            {
                Id = bookAddDto.Id,
                Title = bookAddDto.Title,
                Author = bookAddDto.Author,
                Category = bookAddDto.Category,
                Price = bookAddDto.Price,
                Stock = bookAddDto.Stock,
                PageCount = bookAddDto.PageCount,
                PublishedYear = bookAddDto.PublishedYear,
                isAvailable = bookAddDto.isAvailable
            };
            _bookService.AddBookAsync(newBook);
            return Ok(newBook);
        }


        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateBook([FromBody] UpdateBookDto updateBookDto)
        {
            if (updateBookDto.Id <= 0)
            {
                return BadRequest();
            }

            var existingBook = await _bookService.GetByIdAsync(updateBookDto.Id);
            if (existingBook == null)
            {
                return NotFound();
            }

            existingBook.Title = updateBookDto.Title;
            existingBook.Author = updateBookDto.Author;
            existingBook.Category = updateBookDto.Category;
            existingBook.Price = updateBookDto.Price;
            existingBook.Stock = updateBookDto.Stock;
            existingBook.PageCount = updateBookDto.PageCount;
            existingBook.PublishedYear = updateBookDto.PublishedYear;
            existingBook.isAvailable = updateBookDto.isAvailable;


            await _bookService.UpdateBookAsync(existingBook);

            return Ok(existingBook);
        }

        [HttpPatch("{id:int}/stock")]
        public async Task<ActionResult<Book>> UpdatedStock( [FromBody] UpdatedStockDto updatedStockDto)
        {
            
            if (updatedStockDto .Stock < 0)
            {
                return BadRequest("Stock cannot be negative.");
            }


            var existingBook = await _bookService.GetByIdAsync(updatedStockDto.Id);
            if (existingBook == null)
            {
                return NotFound("Kitab tapılmadı.");
            }

      
            existingBook.Stock = updatedStockDto.Stock;

           
            await _bookService.UpdateBookAsync(existingBook);

            return Ok(existingBook);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteBook([FromBody] DeleteBookDto deleteBookDto)
        {
            if(deleteBookDto.Id <= 0)
            {
                return BadRequest("Invalid book ID.");
            }

            var existingBook = await _bookService.GetByIdAsync(deleteBookDto.Id);
            if (existingBook == null) return NotFound();

            await _bookService.DeleteBookAsync(existingBook);
            return Ok(existingBook);
        }

        [HttpGet("search/title")]
        public async Task<ActionResult<Book>> SearchName([FromBody] SearchNameDto searchNameDto)
        {
            if(searchNameDto.Title == null)
            {
                return BadRequest("Title is required.");
            }
            var existingBook = await _bookService.SearchNameAsync(searchNameDto.Title);
            if (existingBook == null) return NotFound();
            return Ok(existingBook);
        }

        [HttpGet("search/author")]
        public async Task<ActionResult<Book>> SearchAuthor([FromBody] SearchAuthorDto searchAuthorDto)
        {
            if(searchAuthorDto.Author == null)
            {
                return BadRequest("Author is required.");
            }
            var existingBook = await _bookService.SearchAuthorAsync(searchAuthorDto.Author);
            if (existingBook == null) return NotFound();
            return Ok(existingBook);
        }

        [HttpGet("search/category")]
        public async Task<ActionResult<Book>> SearchCategory([FromBody] SearchCategoryDto searchCategoryDto)
        {
            if(searchCategoryDto.Category == null)
            {
                return BadRequest("Category is required.");
            }
            var existingBook = await _bookService.SearchCategoryAsync(searchCategoryDto.Category);
            if (existingBook == null) return NotFound();
            return Ok(existingBook);
        }

        [HttpGet("category/{category}")]
        public async Task<ActionResult<List<Book>>> FilterByCategory(string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return BadRequest("Category is required.");
            }

            var filteredBooks = await _bookService.FilterByCategoryAsync(category);

            if (filteredBooks == null || !filteredBooks.Any())
            {
                return NotFound("Bu kateqoriyaya uyğun kitab tapılmadı.");
            }

            return Ok(filteredBooks);
        }

        [HttpGet("filter/price")]
        public async Task<ActionResult<List<Book>> > FilterByPrice([FromBody] FilterPriceDto filterPriceDto)
        {
            var min = filterPriceDto.MinPrice;
            var max = filterPriceDto.MaxPrice;

            if (min.HasValue && min < 0) return BadRequest(new { message = "Minimum price can not be negative" });
            if (max.HasValue && max < 0) return BadRequest(new { message = "Maximum price can not be negative" });
            if (min.HasValue && max.HasValue && min > max) return BadRequest(new { message = "Minimum value can not be greater than maximum value" });

            var query = await _bookService.FilterByPriceAsync(min, max);
            return Ok(query);
        }

        [HttpGet("filter/available")]
        public async Task<ActionResult<List<Book>>> FilterByActiveAndStock()
        {
            var filteredBooks = await _bookService.FilterByActiveAndStockAsync();
            if (!filteredBooks.Any()) return NotFound();
            return Ok(filteredBooks);
        }

        [HttpGet("year/{PublishedYear:int}")]
        public async Task<ActionResult<List<Book>>> FilterByPublishedYear(int PublishedYear)
        {
            var filteredBooks = await _bookService.FilterByPublishedYearAsync(PublishedYear);
            if (!filteredBooks.Any()) return NotFound();
            return Ok(filteredBooks);
        }

        [HttpGet("sort/price")]
        public async Task<ActionResult<List<Book>>> SortedByPrice()
        {
            var sortedBooks = await _bookService.SortedByPriceAsync();
            if (!sortedBooks.Any()) return NotFound();
            return Ok(sortedBooks);
        }

        [HttpGet("statistics")]
        public async Task<ActionResult>  GetStatistics()
        {
            if (_bookService.GetAllAsync().Result.Any()) return NotFound();

           var statics = await _bookService.GetStatisticsAsync();

            return Ok(statics);
        }
    }
}