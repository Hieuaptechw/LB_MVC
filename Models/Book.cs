namespace Library.Models
{
    public class Book
    {
        int Id { get; set; }
        string Title { get; set; }
        string Author { get; set; }
        int YearPublished { get; set; }
        Category Category { get; set; }

        int quantity { get; set; }


    }
}
