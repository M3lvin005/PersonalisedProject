using System;
using System.Collections.Generic;

namespace PersonalizedProject.Domain.Entity
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public int AuthorId { get; set; }
        public Author Author { get; set; } = null!;
        public DateTime PublicationDate { get; set; }
        public string Summary { get; set; } = null!;
        public ICollection<Genre> Genres { get; set; } = new List<Genre>();
        public ICollection<ReadingList> ReadingLists { get; set; } = new List<ReadingList>();
    }
}
