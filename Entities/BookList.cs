using WebApplication5.Models;

namespace WebApplication5.Entities
{
    public class BookList
    {
        private readonly static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "Book 1", Author = "Author 1", Category = "Category 1", Price = 10, Stock = 5, PageCount = 100, PublishedYear = 2020, isAvailable = true },
            new Book { Id = 2, Title = "Book 2", Author = "Author 2", Category = "Category 2", Price = 15, Stock = 3, PageCount = 150, PublishedYear = 2021, isAvailable = true },
            new Book { Id = 3, Title = "Book 3", Author = "Author 3", Category = "Category 3", Price = 20, Stock = 0, PageCount = 200, PublishedYear = 2022, isAvailable = false },
            new Book { Id = 4, Title = "C# Programming", Author = "John Smith", Category = "Technology", Price = 35, Stock = 12, PageCount = 450, PublishedYear = 2023, isAvailable = true },
            new Book { Id = 5, Title = "Clean Code", Author = "Robert C. Martin", Category = "Technology", Price = 45, Stock = 8, PageCount = 464, PublishedYear = 2008, isAvailable = true },
            new Book { Id = 6, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", Category = "Classic", Price = 12, Stock = 4, PageCount = 180, PublishedYear = 1925, isAvailable = true },
            new Book { Id = 7, Title = "1984", Author = "George Orwell", Category = "Dystopian", Price = 18, Stock = 6, PageCount = 328, PublishedYear = 1949, isAvailable = true },
            new Book { Id = 8, Title = "To Kill a Mockingbird", Author = "Harper Lee", Category = "Classic", Price = 14, Stock = 0, PageCount = 281, PublishedYear = 1960, isAvailable = false },
            new Book { Id = 9, Title = "Atomic Habits", Author = "James Clear", Category = "Self-Help", Price = 25, Stock = 15, PageCount = 320, PublishedYear = 2018, isAvailable = true },
            new Book { Id = 10, Title = "The Alchemist", Author = "Paulo Coelho", Category = "Fiction", Price = 16, Stock = 10, PageCount = 208, PublishedYear = 1988, isAvailable = true },
            new Book { Id = 11, Title = "Sapiens", Author = "Yuval Noah Harari", Category = "History", Price = 30, Stock = 7, PageCount = 443, PublishedYear = 2014, isAvailable = true },
            new Book { Id = 12, Title = "Design Patterns", Author = "Erich Gamma", Category = "Technology", Price = 55, Stock = 2, PageCount = 395, PublishedYear = 1994, isAvailable = true }
        };

        public static List<Book> GetBooks() => _books;


    }
}
