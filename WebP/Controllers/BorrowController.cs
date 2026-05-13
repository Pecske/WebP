using Microsoft.AspNetCore.Mvc;
using WebP.Dto;
using WebP.Service;
using static WebP.Service.BookBorrowService;

namespace WebP.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BorrowController : ControllerBase
    {

        private readonly BookBorrowService _bookBorrowService;
        private readonly UserService _userService;
        private readonly BookService _bookService;

        public BorrowController(BookBorrowService bookBorrowService, UserService userService, BookService bookService)
        {
            _bookBorrowService = bookBorrowService;
            _userService = userService;
            _bookService = bookService;
        }


        [HttpPost]
        public async Task<ActionResult<TransferObject<BookBorrowDto>>> BorrowBook(BorrowBookRequest request)
        {
            return await ControllerHelper.Wrap<BookBorrowDto>(() => AssignBookToUserAsync(request.UserId, request.BorrowedBook, false));
        }

        [HttpDelete]
        public async Task<ActionResult<TransferObject<BookBorrowDto>>> ReturnBook(BorrowBookRequest request)
        {
            return await ControllerHelper.Wrap<BookBorrowDto>(() => ReturnBookAsync(request.UserId, request.BorrowedBook));
        }

        [HttpPut]
        public async Task<ActionResult<TransferObject<BookBorrowDto>>> UpdateBookBorrow(BorrowBookRequest request)
        {
            return await ControllerHelper.Wrap<BookBorrowDto>(() => AssignBookToUserAsync(request.UserId, request.BorrowedBook, true));
        }

        [HttpGet("{userId}")]
        public async Task<ActionResult<TransferObject<List<BookBorrowDto>>>> GetBorrowedBooks(int userId)
        {
            return await ControllerHelper.Wrap<List<BookBorrowDto>>(async () => await _bookBorrowService.GetByUserIdAsync(userId));
        }

        private async Task<BookBorrowDto> AssignBookToUserAsync(int userId, BorrowInfo dto, bool isUpdate)
        {
            var hasBorrowedBookResult = await _bookBorrowService.IsBookBorrowed(dto.BookId);
            //TODO Refactor to use user bookcount instead of counting the borrowed books every time
            if (!await _bookBorrowService.IsUserLimitReached(userId) && !hasBorrowedBookResult)
            {
                var foundUser = await _userService.FindByIdAsync(userId);
                var book = await _bookService.FindByIdAsync(dto.BookId);
                var info = new BookBorrowInfo
                {
                    UserId = foundUser.Id,
                    BookId = book.Id,
                    ReturnDate = dto.ReturnDate
                };
                var result = await _bookBorrowService.SaveOrUpdateAsync(info, isUpdate);
                await _userService.ManageBookCounter(userId);
                return result;
            }
            else
            {
                throw new InvalidOperationException("The user has reached the maximum number of borrowed books or the book is already borrowed.");
            }
        }

        private async Task<BookBorrowDto> ReturnBookAsync(int userId, BorrowInfo dto)
        {
            var result = await _bookBorrowService.DeleteAsync(userId, dto.BookId);
            await _userService.ManageBookCounter(userId, false);
            return result;
        }
    }
}
