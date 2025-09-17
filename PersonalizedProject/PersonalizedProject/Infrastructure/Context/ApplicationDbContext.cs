using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PersonalizedProject.Domain.Entity;

namespace PersonalizedProject.Infrastructure.Context
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        //  Books table
        public DbSet<Book>  Books { get; set; }
        public DbSet<Author> Authors { get; set; }  
        public DbSet<Genre> Genres { get; set; }
        public DbSet<ReadingList> ReadingLists { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

           builder.Entity<Book>()
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .IsRequired();

            // Book <-> ReadingList (many-to-many)
            builder.Entity<Book>()
                .HasMany(b => b.ReadingLists)
                .WithMany(rl => rl.Books);

            // === Seeding data ===
            SeedAuthors(builder);
            SeedGenres(builder);
            SeedBooks(builder);
            SeedBookGenres(builder);
        }

        private void SeedAuthors(ModelBuilder builder)
        {
            builder.Entity<Author>().HasData(
                new Author { Id = 1, Name = "J.K. Rowling" },
                new Author { Id = 2, Name = "George R.R. Martin" },
                new Author { Id = 3, Name = "J.R.R. Tolkien" },
                new Author { Id = 4, Name = "Agatha Christie" },
                new Author { Id = 5, Name = "Stephen King" }
            );
        }

        private void SeedGenres(ModelBuilder builder)
        {
            builder.Entity<Genre>().HasData(
                new Genre { Id = 1, Name = "Fantasy" },
                new Genre { Id = 2, Name = "Mystery" },
                new Genre { Id = 3, Name = "Thriller" },
                new Genre { Id = 4, Name = "Horror" },
                new Genre { Id = 5, Name = "Adventure" }
            );
        }

        private void SeedBooks(ModelBuilder builder)
        {
            builder.Entity<Book>().HasData(
                new Book { Id = 1, Title = "Harry Potter and the Sorcerer's Stone", AuthorId = 1, PublicationDate = new DateTime(1997, 6, 26), Summary = "First book in the Harry Potter series." },
                new Book { Id = 2, Title = "A Game of Thrones", AuthorId = 2, PublicationDate = new DateTime(1996, 8, 6), Summary = "First book in A Song of Ice and Fire." },
                new Book { Id = 3, Title = "The Hobbit", AuthorId = 3, PublicationDate = new DateTime(1937, 9, 21), Summary = "Bilbo Baggins goes on an unexpected journey." },
                new Book { Id = 4, Title = "Murder on the Orient Express", AuthorId = 4, PublicationDate = new DateTime(1934, 1, 1), Summary = "Hercule Poirot investigates a murder on a train." },
                new Book { Id = 5, Title = "The Shining", AuthorId = 5, PublicationDate = new DateTime(1977, 1, 28), Summary = "A family experiences supernatural events in a hotel." },
                new Book { Id = 6, Title = "Harry Potter and the Chamber of Secrets", AuthorId = 1, PublicationDate = new DateTime(1998, 7, 2), Summary = "Second book in the Harry Potter series." },
                new Book { Id = 7, Title = "A Clash of Kings", AuthorId = 2, PublicationDate = new DateTime(1998, 11, 16), Summary = "Second book in A Song of Ice and Fire." },
                new Book { Id = 8, Title = "The Fellowship of the Ring", AuthorId = 3, PublicationDate = new DateTime(1954, 7, 29), Summary = "First part of the Lord of the Rings trilogy." },
                new Book { Id = 9, Title = "And Then There Were None", AuthorId = 4, PublicationDate = new DateTime(1939, 11, 6), Summary = "Ten strangers are lured to an island, then murdered one by one." },
                new Book { Id = 10, Title = "It", AuthorId = 5, PublicationDate = new DateTime(1986, 9, 15), Summary = "A terrifying entity haunts the town of Derry." },
                new Book { Id = 11, Title = "Harry Potter and the Prisoner of Azkaban", AuthorId = 1, PublicationDate = new DateTime(1999, 7, 8), Summary = "Third book in the Harry Potter series." },
                new Book { Id = 12, Title = "A Storm of Swords", AuthorId = 2, PublicationDate = new DateTime(2000, 8, 8), Summary = "Third book in A Song of Ice and Fire." },
                new Book { Id = 13, Title = "The Two Towers", AuthorId = 3, PublicationDate = new DateTime(1954, 11, 11), Summary = "Second part of the Lord of the Rings trilogy." },
                new Book { Id = 14, Title = "The Murder of Roger Ackroyd", AuthorId = 4, PublicationDate = new DateTime(1926, 6, 1), Summary = "A classic Poirot murder mystery." },
                new Book { Id = 15, Title = "Carrie", AuthorId = 5, PublicationDate = new DateTime(1974, 4, 5), Summary = "A teenage girl discovers her telekinetic powers." },
                new Book { Id = 16, Title = "Harry Potter and the Goblet of Fire", AuthorId = 1, PublicationDate = new DateTime(2000, 7, 8), Summary = "Fourth book in the Harry Potter series." },
                new Book { Id = 17, Title = "A Feast for Crows", AuthorId = 2, PublicationDate = new DateTime(2005, 10, 17), Summary = "Fourth book in A Song of Ice and Fire." },
                new Book { Id = 18, Title = "The Return of the King", AuthorId = 3, PublicationDate = new DateTime(1955, 10, 20), Summary = "Final part of the Lord of the Rings trilogy." },
                new Book { Id = 19, Title = "Death on the Nile", AuthorId = 4, PublicationDate = new DateTime(1937, 11, 1), Summary = "Poirot solves a murder on a Nile river cruise." },
                new Book { Id = 20, Title = "Misery", AuthorId = 5, PublicationDate = new DateTime(1987, 6, 8), Summary = "A writer is held captive by a psychotic fan." }
            );
        }

        private void SeedBookGenres(ModelBuilder builder)
        {
            builder.Entity("BookGenre").HasData(
                new { BooksId = 1, GenresId = 1 },
                new { BooksId = 2, GenresId = 1 },
                new { BooksId = 2, GenresId = 5 },
                new { BooksId = 3, GenresId = 1 },
                new { BooksId = 3, GenresId = 5 },
                new { BooksId = 4, GenresId = 2 },
                new { BooksId = 5, GenresId = 4 },
                new { BooksId = 6, GenresId = 1 },
                new { BooksId = 7, GenresId = 1 },
                new { BooksId = 7, GenresId = 5 },
                new { BooksId = 8, GenresId = 1 },
                new { BooksId = 8, GenresId = 5 },
                new { BooksId = 9, GenresId = 2 },
                new { BooksId = 10, GenresId = 4 },
                new { BooksId = 11, GenresId = 1 },
                new { BooksId = 12, GenresId = 1 },
                new { BooksId = 13, GenresId = 1 },
                new { BooksId = 14, GenresId = 2 },
                new { BooksId = 15, GenresId = 4 },
                new { BooksId = 16, GenresId = 1 },
                new { BooksId = 17, GenresId = 1 },
                new { BooksId = 18, GenresId = 1 },
                new { BooksId = 19, GenresId = 2 },
                new { BooksId = 20, GenresId = 3 }
            );
        }
    }
}
