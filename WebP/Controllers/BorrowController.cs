using Microsoft.AspNetCore.Mvc;
using WebP.Dto;
using WebP.Service;

namespace WebP.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BorrowController : ControllerBase
    {
        private const int MaxBooksPerUser = 5;

        private readonly BookBorrowService _bookBorrowService;
        private readonly UserService _userService;
        private readonly BookService _bookService;

        public BorrowController(BookBorrowService bookBorrowService, UserService userService, BookService bookService)
        {
            _bookBorrowService = bookBorrowService;
            _userService = userService;
            _bookService = bookService;
        }


        [HttpPost("{userId}")]
        public async Task<ActionResult<TransferObject<BookBorrowDto>>> AssignBook(int userId, List<BookDto> dtos)
        {
            return await ControllerHelper.Wrap<BookBorrowDto>(() => AssignBookToUserAsync(userId, dtos, false));
        }

        [HttpDelete("{userId}")]
        public async Task<ActionResult<TransferObject<BookBorrowDto>>> ReturnBook(int userId, List<BookDto> dtos)
        {
            return await ControllerHelper.Wrap<BookBorrowDto>(() => ReturnBookAsync(userId, dtos));
        }

        [HttpPut("{userId}")]
        public async Task<ActionResult<TransferObject<BookBorrowDto>>> UpdateBookBorrow(int userId, List<BookDto> dtos)
        {
            return await ControllerHelper.Wrap<BookBorrowDto>(() => AssignBookToUserAsync(userId, dtos, true));
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<TransferObject<BookBorrowDto>>> GetBorrowedBooks(int userId)
        {
            return await ControllerHelper.Wrap<BookBorrowDto>(async () => await _bookBorrowService.GetByUserIdAsync(userId));
        }

        private async Task<BookBorrowDto> AssignBookToUserAsync(int userId, List<BookDto> dtos, bool isUpdate)
        {
            var bookBorrowDto = await MapToDto(userId, dtos);
            var hasBorrowedBookResult = await _bookBorrowService.HasBorrowedBooks(bookBorrowDto);
            if (!IsUserLimitReached(bookBorrowDto, out var errorMessage) && !hasBorrowedBookResult.HasBorrowedBooks)
            {
                if (!isUpdate)
                {
                    bookBorrowDto.BorrowedBooks.ForEach(item => item.BorrowDate = DateTime.Now);
                }
                var result = await _bookBorrowService.SaveOrUpdateAsync(bookBorrowDto);
                await _userService.ManageBookCounter(userId);
                return result;
            }
            else
            {
                throw new InvalidOperationException(!string.IsNullOrEmpty(errorMessage) ? errorMessage : hasBorrowedBookResult.ErrorMessage);
            }
        }

        private bool IsUserLimitReached(BookBorrowDto dto, out string errorMessage)
        {
            errorMessage = string.Empty;
            if (dto.User.BookCount.HasValue)
            {
                int currentCount = dto.User.BookCount.Value;
                if (currentCount + dto.BorrowedBooks.Count > MaxBooksPerUser)
                {
                    errorMessage = $"User cannot borrow more than {MaxBooksPerUser} books, current number of borrowed books: {currentCount}";
                    return true;
                }
            }
            return false;
        }

        private async Task<BookBorrowDto> ReturnBookAsync(int userId, List<BookDto> dtos)
        {
            var bookBorrowDto = await MapToDto(userId, dtos);
            var result = await _bookBorrowService.DeleteAsync(bookBorrowDto);
            await _userService.ManageBookCounter(userId, false);
            return result;
        }

        private async Task<BookBorrowDto> MapToDto(int userId, List<BookDto> dtos)
        {
            return new BookBorrowDto
            {
                User = await _userService.FindByIdAsync(userId),
                BorrowedBooks = (await Task.WhenAll(dtos
                .Select(async dto => await _bookService.FindByIdAsync(dto.Id))))
                .Select(item => new BorrowInfoDto { Book = item })
                .ToList()
            };
        }
    }
}
