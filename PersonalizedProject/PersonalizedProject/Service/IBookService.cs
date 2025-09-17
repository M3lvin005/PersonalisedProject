using PersonalizedProject.Domain.Contracts;

namespace PersonalizedProject.Service
{
    public interface IBookService
    {
        Task<BookResponse> CreateBookAsync(BookCreateRequest request);
        Task<IEnumerable<BookResponse>> GetAllBooksAsync();
        Task<BookResponse> GetBookByIdAsync(int id);
        Task<IEnumerable<BookResponse>> SearchBooksAsync(string query);
        Task<IEnumerable<BookResponse>> GetBooksByGenreAsync(int genreId);
        Task<BookResponse> UpdateBookAsync(int id, BookUpdateRequest request);
        Task DeleteBookAsync(int id);
    }
}
