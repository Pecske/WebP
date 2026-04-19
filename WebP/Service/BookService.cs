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

        public async Task<TransferObject<List<BookDto>>> FindAllAsync(int? start, int? amount)
        {
            try
            {
                var all = await _bookRepository.FindAllAsync();
                var paged = await _bookRepository.FindPagedAsync(start, amount);
                return new TransferObject<List<BookDto>>
                {
                    Paging = new Pagination
                    {
                        Start = start,
                        Amount = amount,
                        Total = all.Count()
                    },
                    Data = paged.Select(b => b.ToBookDto()).ToList()
                };
            }
            catch (Exception ex)
            {
                return new TransferObject<List<BookDto>>
                {
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<TransferObject<BookDto>> FindByIdAsync(int id)
        {
            try
            {
                var found = await _bookRepository.FindByIdAsync(id);
                if (found != null)
                {
                    return new TransferObject<BookDto>
                    {
                        Data = found.ToBookDto()
                    };
                }
                else
                {
                    return new TransferObject<BookDto>
                    {
                        Errors = new List<string> { $"Book with id: {id} not found." }
                    };
                }
            }
            catch (Exception ex)
            {
                return new TransferObject<BookDto>
                {
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<TransferObject<BookDto>> SaveOrUpdateAsync(BookDto bookDto)
        {
            try
            {
                var entity = bookDto.ToBook();
                var saved = await _bookRepository.SaveOrUpdateAsync(entity);
                return new TransferObject<BookDto>
                {
                    Data = saved.ToBookDto()
                };
            }
            catch (Exception ex)
            {
                return new TransferObject<BookDto>
                {
                    Errors = new List<string> { ex.Message }
                };
            }
        }

        public async Task<TransferObject<BookDto>> DeleteByIdAsync(int id)
        {
            try
            {
                var deleted = await _bookRepository.DeleteByIdAsync(id);
                if (deleted != null)
                {
                    return new TransferObject<BookDto>
                    {
                        Data = deleted.ToBookDto()
                    };
                }
                else
                {
                    return new TransferObject<BookDto>
                    {
                        Errors = new List<string> { $"Book with id: {id} not found." }
                    };
                }
            }
            catch (Exception ex)
            {
                return new TransferObject<BookDto>
                {
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}
