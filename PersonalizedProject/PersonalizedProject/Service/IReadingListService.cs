using PersonalizedProject.Domain.Contracts;
using PersonalizedProject.Service;

namespace PersonalizedProject.Service
{
    public interface IReadingListService
    {
        Task<ReadingListResponse> GetUserReadingListAsync(string userId);
        Task<ReadingListAddResponse> AddBookAsync(string userId, int bookId);
        Task<ReadingListRemoveResponse> RemoveBookAsync(string userId, int bookId);
        Task<AllReadingListResponse> GetAllReadingListResponseAsync();
    }
}
