using WebP.Dto;
using WebP.Repository;
using WebP.Utils;

namespace WebP.Service
{
    public class BookBorrowService
    {
        private readonly BookBorrowRepository _bookBorrowRepository;

        public BookBorrowService(BookBorrowRepository bookBorrowRepository)
        {
            _bookBorrowRepository = bookBorrowRepository;
        }
        public async Task<BookBorrowDto> SaveOrUpdateAsync(BookBorrowDto bookBorrowDto)
        {
            var bookBorrows = bookBorrowDto.ToBookBorrow();
            var saved = await _bookBorrowRepository.SaveOrUpdateBatchAsync(bookBorrows);
            return saved.ToBookBorrowDto();
        }

        public async Task<BookBorrowDto> GetByUserIdAsync(int userId)
        {
            var borrowedBooks = await _bookBorrowRepository.GetByUserIdAsync(userId);
            return borrowedBooks.ToBookBorrowDto();
        }

        public async Task<BookBorrowDto> GetByBookIdAsync(int bookId)
        {
            var borrowedBooks = await _bookBorrowRepository.GetByBookIdAsync(bookId);
            return borrowedBooks.ToBookBorrowDto();
        }

        public async Task<bool> IsBookBorrowed(BookDto dto)
        {
            if ((await GetByBookIdAsync(dto.Id))?.Id > 0)
            {
                return true;
            }
            return false;
        }

        public async Task<BorrowedBooksInfo> HasBorrowedBooks(BookBorrowDto dto)
        {
            List<BookDto> borrowedBooks = new List<BookDto>();
            foreach (var item in dto.BorrowedBooks)
            {
                if (await IsBookBorrowed(item.Book))
                {
                    borrowedBooks.Add(item.Book);
                }
            }
            if (borrowedBooks.Any())
            {
                string message = $"The following books are already borrowed: {string.Join(", ", borrowedBooks.Select(item => item.Title))}";
                return new BorrowedBooksInfo() { HasBorrowedBooks = true, ErrorMessage = message };
            }
            return new BorrowedBooksInfo() { HasBorrowedBooks = false, ErrorMessage = string.Empty };
        }

        public async Task<BookBorrowDto> DeleteAsync(BookBorrowDto bookBorrowDto)
        {
            var bookBorrows = bookBorrowDto.ToBookBorrow();
            var deleted = (await Task.WhenAll(bookBorrows
                .Select(async item => await _bookBorrowRepository.DeleteByUserAndBookAsync(item.User.Id, item.Book.Id))))
                .ToList();
            return deleted.ToBookBorrowDto();
        }

        public struct BorrowedBooksInfo
        {
            public bool HasBorrowedBooks { get; set; }
            public string ErrorMessage { get; set; }
        }
    }
}
