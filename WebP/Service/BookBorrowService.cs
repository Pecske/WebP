using System.Threading.Tasks;
using WebP.Domains;
using WebP.Dto;
using WebP.Repository;
using WebP.Utils;

namespace WebP.Service
{
    public class BookBorrowService
    {
        private const int DefaultBorrowDays = 14;
        private const int MaxBooksPerUser = 5;



        private readonly BookBorrowRepository _bookBorrowRepository;

        public BookBorrowService(BookBorrowRepository bookBorrowRepository)
        {
            _bookBorrowRepository = bookBorrowRepository;
        }
        public async Task<BookBorrowDto> SaveOrUpdateAsync(BookBorrowInfo info, bool update)
        {
            var bookBorrows = new BookBorrow
            {
                User = new User() { Id = info.UserId },
                Book = new Book() { Id = info.BookId },
                ReturnDate = DateTime.TryParse(info.ReturnDate, out var parsedDate) ? parsedDate : DateTime.Now.AddDays(DefaultBorrowDays)
            };
            if (!update)
            {
                bookBorrows.BorrowDate = DateTime.Now;
            }
            var saved = await _bookBorrowRepository.SaveOrUpdateAsync(bookBorrows);
            return saved.ToBookBorrowDto();
        }

        public async Task<List<BookBorrowDto>> GetByUserIdAsync(int userId)
        {
            var borrowedBooks = await _bookBorrowRepository.GetByUserIdAsync(userId);
            return borrowedBooks.Select(item => item.ToBookBorrowDto()).ToList();
        }

        public async Task<BookBorrowDto> GetByBookIdAsync(int bookId)
        {
            var borrowedBooks = (await _bookBorrowRepository.GetByBookIdAsync(bookId));
            return borrowedBooks.ToBookBorrowDto();
        }
        public async Task<bool> IsBookBorrowed(int bookId)
        {
            try
            {
                var result = (await GetByBookIdAsync(bookId)).BorrowedBook?.Book;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public async Task<bool> IsUserLimitReached(int userId)
        {
            var borrowedBooks = await GetByUserIdAsync(userId);
            if (borrowedBooks.Count >= MaxBooksPerUser)
            {
                return true;
            }
            return false;
        }

        public async Task<BookBorrowDto> DeleteAsync(int userId, int bookId)
        {
            var deleted = await _bookBorrowRepository.GetByUserAndBookAsync(userId, bookId);
            await _bookBorrowRepository.DeleteByUserAndBookAsync(userId, bookId);
            return deleted.ToBookBorrowDto();
        }

        public struct BookBorrowInfo
        {
            public int UserId { get; set; }
            public int BookId { get; set; }
            public string ReturnDate { get; set; }
        }
    }
}
