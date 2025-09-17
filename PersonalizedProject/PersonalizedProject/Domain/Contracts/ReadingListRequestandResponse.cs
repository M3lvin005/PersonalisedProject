namespace PersonalizedProject.Domain.Contracts
{
    public class AllReadingListResponse
    {
        public List<ReadingListResponse> ReadingLists { get; set; } = new();
    }

    public class ReadingListResponse
    {
        public string UserId { get; set; }
        public List<ReadingListBookResponse> Books { get; set; } = new();
    }
    public class ReadingListBookResponse
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string AuthorName { get; set; }
        public List<string> Genres { get; set; } = new();
    }

    public class ReadingListAddResponse
    {
        public string Message { get; set; }
        public int BookId { get; set; }
    }

    public class ReadingListRemoveResponse
    {
        public string Message { get; set; }
        public int BookId { get; set; }
    }
}
