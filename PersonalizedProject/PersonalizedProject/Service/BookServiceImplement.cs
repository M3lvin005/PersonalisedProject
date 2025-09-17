using Microsoft.EntityFrameworkCore;
using PersonalizedProject.Domain.Contracts;
using PersonalizedProject.Domain.Entity;
using PersonalizedProject.Infrastructure.Context;

namespace PersonalizedProject.Service
{
    public class BookServiceImplement : IBookService
    {
        private readonly ApplicationDbContext _context;
        public BookServiceImplement(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<BookResponse> CreateBookAsync(BookCreateRequest request)
        {
            var author = await _context.Authors.FindAsync(request.AuthorId);
            if (author == null) throw new Exception("Author not found");

            var genres = await _context.Genres
                .Where(g => request.GenreIds.Contains(g.Id))
                .ToListAsync();

            var book = new Book
            {
                Title = request.Title,
                AuthorId = request.AuthorId,
                PublicationDate = request.PublicationDate,
                Summary = request.Summary,
                Genres = genres
            };

            _context.Books.Add(book);
            await _context.SaveChangesAsync();

            // Reload book including navigation properties
            var createdBook = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .FirstOrDefaultAsync(b => b.Id == book.Id);

            return new BookResponse
            {
                Id = createdBook.Id,
                Title = createdBook.Title,
                AuthorName = createdBook.Author?.Name ?? "Unknown",
                PublicationDate = createdBook.PublicationDate,
                Summary = createdBook.Summary,
                Genres = createdBook.Genres?.Select(g => g.Name).ToList() ?? new List<string>()
            };
        }

        public async Task<IEnumerable<BookResponse>> GetAllBooksAsync()
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .ToListAsync();

            return books.Select(b => new BookResponse
            {
                Id = b.Id,
                Title = b.Title,
                AuthorName = b.Author?.Name ?? "Unknown",
                PublicationDate = b.PublicationDate,
                Summary = b.Summary,
                Genres = b.Genres?.Select(g => g.Name).ToList() ?? new List<string>()
            });
        }

        public async Task<BookResponse> GetBookByIdAsync(int id)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return null;

            return new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                AuthorName = book.Author?.Name ?? "Unknown",
                PublicationDate = book.PublicationDate,
                Summary = book.Summary,
                Genres = book.Genres?.Select(g => g.Name).ToList() ?? new List<string>()
            };
        }

        public async Task<IEnumerable<BookResponse>> SearchBooksAsync(string query)
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .Where(b => b.Title.Contains(query) || b.Author.Name.Contains(query) || b.Summary.Contains(query) || b.Genres.Any(g => g.Name.Contains(query)))
                .ToListAsync();

            return books.Select(b => new BookResponse
            {
                Id = b.Id,
                Title = b.Title,
                AuthorName = b.Author?.Name ?? "Unknown",
                PublicationDate = b.PublicationDate,
                Summary = b.Summary,
                Genres = b.Genres?.Select(g => g.Name).ToList() ?? new List<string>()
            });
        }

        public async Task<IEnumerable<BookResponse>> GetBooksByGenreAsync(int genreId)
        {
            var books = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .Where(b => b.Genres.Any(g => g.Id == genreId))
                .ToListAsync();

            return books.Select(b => new BookResponse
            {
                Id = b.Id,
                Title = b.Title,
                AuthorName = b.Author?.Name ?? "Unknown",
                PublicationDate = b.PublicationDate,
                Summary = b.Summary,
                Genres = b.Genres?.Select(g => g.Name).ToList() ?? new List<string>()
            });
        }

        public async Task<BookResponse> UpdateBookAsync(int id, BookUpdateRequest request)
        {
            var book = await _context.Books
                .Include(b => b.Author)
                .Include(b => b.Genres)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null) return null;

            // Update properties
            book.Title = request.Title;
            book.PublicationDate = request.PublicationDate;
            book.Summary = request.Summary;

            // Update genres if provided
            if (request.GenreIds != null && request.GenreIds.Any())
            {
                var genres = await _context.Genres
                    .Where(g => request.GenreIds.Contains(g.Id))
                    .ToListAsync();
                book.Genres = genres;
            }

            await _context.SaveChangesAsync();

            return new BookResponse
            {
                Id = book.Id,
                Title = book.Title,
                AuthorName = book.Author?.Name ?? "Unknown", // Safe null check
                PublicationDate = book.PublicationDate,
                Summary = book.Summary,
                Genres = book.Genres?.Select(g => g.Name).ToList() ?? new List<string>() // Safe null check
            };
        }


        public async Task DeleteBookAsync(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return;

            _context.Books.Remove(book);
            await _context.SaveChangesAsync();
        }
    }
}
