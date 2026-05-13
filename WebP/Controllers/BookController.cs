using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.Intrinsics.Arm;
using WebP.Db;
using WebP.Domains;
using WebP.Dto;
using WebP.Repository;
using WebP.Service;

namespace WebP.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;
        private readonly BookBorrowService _bookBorrowService;

        private readonly ILogger<BookController> _logger;

        public BookController(ILogger<BookController> logger, BookService bookService, BookBorrowService bookBorrowService)
        {
            _logger = logger;
            _bookService = bookService;
            _bookBorrowService = bookBorrowService;
        }

        [HttpGet]
        public async Task<ActionResult<TransferObject<List<BookDto>>>> Get(int start = 1, int count = 100)
        {
            var all = await ControllerHelper.Wrap(() => _bookService.FindAllAsync());
            if (all.Errors == null || all.Errors.Count == 0)
            {
                var pagInfo = new Pagination
                {
                    Start = start,
                    Count = count,
                    Total = all.Data.Count
                };
                return await ControllerHelper.Wrap(() => FindPagedBooksAsync(start, count), pagInfo);
            }
            return all;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TransferObject<BookDto>>> GetById(int id)
        {
            return await ControllerHelper.Wrap(() => _bookService.FindByIdAsync(id));
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<TransferObject<BookDto>>> Post(BookDto book)
        {
            return await ControllerHelper.Wrap(() => _bookService.SaveOrUpdateAsync(book));
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<TransferObject<BookDto>>> Delete(int id)
        {
            return await ControllerHelper.Wrap(() => _bookService.DeleteByIdAsync(id));
        }

        private async Task<List<BookDto>> FindPagedBooksAsync(int start, int count)
        {
            var result = await _bookService.FindPagedAsync(start, count);
            foreach (var item in result)
            {
                var isBorrowed = await _bookBorrowService.IsBookBorrowed(item.Id);
                item.IsBorrowed = isBorrowed;
            }
            return result;
        }
    }
}
