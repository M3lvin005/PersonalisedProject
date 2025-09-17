namespace PersonalizedProject.Domain.Contracts
{
    public class BookCreateRequest
    {
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public DateTime PublicationDate { get; set; }
        public string Summary { get; set; }
        public List<int> GenreIds { get; set; } = new();
    }

    public class BookUpdateRequest
    {
        public string Title { get; set; }
        public int AuthorId { get; set; }
        public DateTime PublicationDate { get; set; }
        public string Summary { get; set; }
        public List<int> GenreIds { get; set; } = new();
    }

    public class BookResponse
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public DateTime PublicationDate { get; set; }
        public string Summary { get; set; }
        public List<string> Genres { get; set; } = new();
    }

    public class AuthorCreateRequest
    {
        public string Name { get; set; } = null!;
    }

    public class AuthorResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

    public class GenreCreateRequest
    {
        public string Name { get; set; } = null!;
    }

    public class GenreResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
    }

   
}
