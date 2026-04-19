using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        private readonly ILogger<BookController> _logger;

        public BookController(ILogger<BookController> logger, BookService bookService)
        {
            _logger = logger;
            _bookService = bookService;
        }

        [HttpGet]
        public async Task<ActionResult<TransferObject<List<BookDto>>>> Get(int? start, int? count)
        {
            return await _bookService.FindAllAsync(start, count);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TransferObject<BookDto>>> GetById(int id)
        {
            return await _bookService.FindByIdAsync(id);
        }

        [HttpPost]
        public async Task<ActionResult<TransferObject<BookDto>>> Post(BookDto book)
        {
            return await _bookService.SaveOrUpdateAsync(book);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<TransferObject<BookDto>>> Delete(int id)
        {
            return await _bookService.DeleteByIdAsync(id);
        }
    }
}
