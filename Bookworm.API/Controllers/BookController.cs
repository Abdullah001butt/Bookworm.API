using Bookworm.DTO.Books;
using Bookworm.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookworm.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BookController(IBookService bookService)
        {
            _bookService = bookService;
        }

        private Guid GetUserId() =>
            Guid.Parse(User.FindFirstValue("userId") ?? throw new Exception("Invalid Token"));

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateBook([FromForm] BookCreateDto dto, IFormFile image)
        {
            if (image == null || image.Length == 0)
                return BadRequest("Image file is required");

            var userId = GetUserId();
            var result = await _bookService.CreateBookAsync(dto, image, GetUserId());
            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetBooks([FromQuery] int page = 1, [FromQuery] int limit = 5)
        {
            var result = await _bookService.GetAllBooksAsync(page, limit);
            return Ok(result);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetUserBooks()
        {
            var result = await _bookService.GetUserBooksAsync(GetUserId());
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBook(Guid id)
        {
            var success = await _bookService.DeleteBookAsync(id, GetUserId());
            return success ? Ok(new { message = "Book Deleted" }) : Unauthorized();
        }
    }
}
