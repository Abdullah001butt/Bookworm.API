using Bookworm.Common.Helpers;
using Bookworm.Domain.Entities;
using Bookworm.DTO.Books;
using Bookworm.Repositories.Interfaces;
using Bookworm.Services.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Bookworm.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _bookRepo;
        private readonly ICloudinaryHelper _cloudinary;

        public BookService(IBookRepository bookRepo, ICloudinaryHelper cloudinary)
        {
            _bookRepo = bookRepo;
            _cloudinary = cloudinary;
        }

        public async Task<BookResponseDto> CreateBookAsync(BookCreateDto dto, IFormFile image, Guid userId)
        {
            var imageUrl = await _cloudinary.UploadImageAsync(image);

            var book = new Book
            {
                Title = dto.Title,
                Caption = dto.Caption,
                BookImage = imageUrl,
                Rating = dto.Rating,
                UserId = userId
            };

            await _bookRepo.AddAsync(book);

            return new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Caption = book.Caption,
                BookImage = book.BookImage,
                Rating = book.Rating,
                UserId = userId,
                Username = book.User?.Username ?? "",
                ProfileImage = book.User?.ProfileImage ?? ""
            };
        }

        public async Task<bool> DeleteBookAsync(Guid bookId, Guid userId)
        {
            var book = await _bookRepo.GetByIdAsync(bookId);
            if (book == null || book.UserId != userId) return false;

            await _cloudinary.DeleteImageAsync(book.BookImage);
            await _bookRepo.DeleteAsync(book);

            return true;
        }

        public async Task<PaginatedBooksDto> GetAllBooksAsync(int page, int limit)
        {
            var books = await _bookRepo.GetAllAsync(page, limit);
            var total = await _bookRepo.CountAsync();

            var dtoList = books.Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Caption = b.Caption,
                BookImage = b.BookImage,
                Rating = b.Rating,
                UserId = b.UserId,
                Username = b.User?.Username ?? "",
                ProfileImage = b.User?.ProfileImage ?? ""
            });

            return new PaginatedBooksDto
            {
                Books = dtoList,
                CurrentPage = page,
                TotalBooks = total,
                TotalPages = (int)Math.Ceiling((double)total / limit)
            };
        }

        public async Task<IEnumerable<BookResponseDto>> GetUserBooksAsync(Guid userId)
        {
            var books = await _bookRepo.GetByUserAsync(userId);

            return books.Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Caption = b.Caption,
                BookImage = b.BookImage,
                Rating = b.Rating,
                UserId = b.UserId,
                Username = b.User?.Username ?? "",
                ProfileImage = b.User?.ProfileImage ?? ""
            });
        }
    }
}