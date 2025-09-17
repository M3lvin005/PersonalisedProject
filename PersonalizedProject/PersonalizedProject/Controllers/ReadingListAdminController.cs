using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalizedProject.Service;
using System.Security.Claims;

namespace PersonalizedProject.Controllers
{
    [Route("api/")]

    public class ReadingListAdminController : Controller
    {
        private readonly IReadingListService _readingListService;

        public ReadingListAdminController(IReadingListService readingListService)
        {
            _readingListService = readingListService;
        }

        private string GetUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);

        [HttpPost("api/add/{userId}/{bookId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddBookForUser(int bookId, string userId)
        {
            var response = await _readingListService.AddBookAsync(userId, bookId);
            return Ok(response);
        }

        [HttpGet("admin/readingList")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllUsersReadingList()
        {
            var response = await _readingListService.GetAllReadingListResponseAsync();
            return Ok(response);
        }

        [HttpDelete("{userId}/{bookId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveBookForUser(string userId, int bookId)
        {
            var response = await _readingListService.RemoveBookAsync(userId, bookId);

            if (response == null)
                return NotFound();
            return Ok(response);
        }

    }
}
