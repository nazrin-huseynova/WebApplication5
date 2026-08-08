namespace WebApplication5.DTOs
{
    public class UpdateBookDto
    {
       public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public int PageCount { get; set; }
        public int PublishedYear { get; set; }
        public bool isAvailable { get; set; }
    }
}
