using System.Collections.Generic;

namespace PersonalizedProject.Domain.Entity
{
    public class ReadingList
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; } = null!;

        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
