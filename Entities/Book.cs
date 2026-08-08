namespace WebApplication5.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string? Title { get; set; } = null;
        public string? Author { get; set; } = null;
        public string? Category { get; set; } = null;
        public decimal Price { get; set; } = 0;
        public int Stock { get; set; } = 0;
        public int PageCount { get; set; } = 0;
        public int PublishedYear { get; set; } = 0;
        public bool isAvailable { get; set; } = false;
    }
}
