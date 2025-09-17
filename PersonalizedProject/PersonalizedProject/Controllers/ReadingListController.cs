using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PersonalizedProject.Service;
using System.Security.Claims;

namespace PersonalizedProject.Controllers
{
    [Route("api/[controller]")]
    [Authorize]
    public class ReadingListController : ControllerBase
    {
        private readonly IReadingListService _readingListService;

        public ReadingListController(IReadingListService readingListService)
        {
            _readingListService = readingListService;
        }

        private string GetUserId() =>
            User.FindFirstValue(ClaimTypes.NameIdentifier);
        [HttpPost("add/{bookId}")]
        public async Task<IActionResult> AddBook(int bookId)
        {
            var userId = GetUserId();
            var response = await _readingListService.AddBookAsync(userId, bookId);
            return Ok(response);
        }
        [HttpGet]
        public async Task<IActionResult> GetReadingList()
        {
            var userId = GetUserId();
            var response = await _readingListService.GetUserReadingListAsync(userId);
            return Ok(response);
        }



        [HttpDelete("remove/{bookId}")]
        public async Task<IActionResult> RemoveBook(int bookId)
        {
            var userId = GetUserId();
            var response = await _readingListService.RemoveBookAsync(userId, bookId);
            return Ok(response);
        }
    }
}
