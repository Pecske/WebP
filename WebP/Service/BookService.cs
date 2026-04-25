using System.Linq;
using WebP.Dto;
using WebP.Repository;
using WebP.Utils;

namespace WebP.Service
{
    public class BookService
    {

        private readonly BookRepository _bookRepository;

        public BookService(BookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public async Task<List<BookDto>> FindPagedAsync(int? start, int? amount)
        {
            var paged = await _bookRepository.FindPagedAsync(start, amount);
            return paged.Select(item => item.ToBookDto()).ToList();
        }

        public async Task<List<BookDto>> FindAllAsync()
        {
            var all = await _bookRepository.FindAllAsync();
            return all.Select(item => item.ToBookDto()).ToList();
        }

        public async Task<BookDto> FindByIdAsync(int id)
        {
            var found = await _bookRepository.FindByIdAsync(id);
            return found.ToBookDto();
        }

        public async Task<BookDto> SaveOrUpdateAsync(BookDto bookDto)
        {
            var saved = await _bookRepository.SaveOrUpdateAsync(bookDto.ToBook());
            return saved.ToBookDto();
        }

        public async Task<BookDto> DeleteByIdAsync(int id)
        {
            var deleted = await _bookRepository.DeleteByIdAsync(id);
            return deleted.ToBookDto();
        }
    }
}
