using Microsoft.EntityFrameworkCore;
using PersonalizedProject.Domain.Contracts;
using PersonalizedProject.Infrastructure.Context;

namespace PersonalizedProject.Service
{
    public class ReadingListServiceImplement : IReadingListService
    {
        private readonly ApplicationDbContext _context;

        public ReadingListServiceImplement(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ReadingListResponse> GetUserReadingListAsync(string userId)
        {
            var user = await _context.Users
                .Include(u => u.ReadingLists)
                    .ThenInclude(rl => rl.Books)
                        .ThenInclude(b => b.Author)
                .Include(u => u.ReadingLists)
                    .ThenInclude(rl => rl.Books)
                        .ThenInclude(b => b.Genres)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            return new ReadingListResponse
            {
                UserId = user.Id,
                Books = user.ReadingLists
                    .SelectMany(rl => rl.Books)
                    .Select(b => new ReadingListBookResponse
                    {
                        BookId = b.Id,
                        Title = b.Title,
                        AuthorName = b.Author.Name,
                        Genres = b.Genres.Select(g => g.Name).ToList()
                    })
                    .ToList()
            };
        }

        
        public async Task<ReadingListAddResponse> AddBookAsync(string userId, int bookId)
        {
            var user = await _context.Users
                .Include(u => u.ReadingLists)
                    .ThenInclude(rl => rl.Books)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return null;

            var readingList = user.ReadingLists.FirstOrDefault() ?? new Domain.Entity.ReadingList { UserId = userId };
            if (!user.ReadingLists.Contains(readingList))
            {
                user.ReadingLists.Add(readingList);
            }

            if (!readingList.Books.Contains(book))
            {
                readingList.Books.Add(book);
                await _context.SaveChangesAsync();
            }

            return new ReadingListAddResponse
            {
                Message = "Book added to reading list successfully",
                BookId = bookId
            };
        }

        public async Task<ReadingListRemoveResponse> RemoveBookAsync(string userId, int bookId)
        {
            var user = await _context.Users
                .Include(u => u.ReadingLists)
                    .ThenInclude(rl => rl.Books)
                .FirstOrDefaultAsync(u => u.Id == userId);

            if (user == null) return null;

            var readingList = user.ReadingLists.FirstOrDefault();
            if (readingList == null) return null;

            var book = readingList.Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) return null;

            readingList.Books.Remove(book);
            await _context.SaveChangesAsync();

            return new ReadingListRemoveResponse
            {
                Message = "Book removed from reading list successfully",
                BookId = bookId
            };
        }

        public async Task<AllReadingListResponse> GetAllReadingListResponseAsync()
        {
            var user = await _context.Users
                .Include(u => u.ReadingLists)
                    .ThenInclude(rl => rl.Books)
                        .ThenInclude(b => b.Author)
                .Include(u => u.ReadingLists)
                    .ThenInclude(rl => rl.Books)
                        .ThenInclude(b => b.Genres)
                .ToListAsync();

            //if (user == null) return null;

            var readingLists = user.Select(user => new ReadingListResponse
            {
                UserId = user.Id,
                Books = user.ReadingLists
            .SelectMany(rl => rl.Books)
            .Select(b => new ReadingListBookResponse
            {
                BookId = b.Id,
                Title = b.Title,
                AuthorName = b.Author.Name,
                Genres = b.Genres.Select(g => g.Name).ToList()
            })
            .ToList()
            }).ToList();

            return new AllReadingListResponse
            {
                ReadingLists = readingLists
            };
        }


    }
}
