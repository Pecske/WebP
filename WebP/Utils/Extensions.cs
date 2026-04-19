using WebP.Domains;
using WebP.Dto;

namespace WebP.Utils
{
    public static class Extensions
    {

        public static BookDto ToBookDto(this Book book)
        {
            return new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Description = book.Description,
                DateOfPublication = book.DateOfPublication
            };
        }

        public static Book ToBook(this BookDto bookDto)
        {
            return new Book
            {
                Id = bookDto.Id,
                Title = bookDto.Title,
                Author = bookDto.Author,
                Description = bookDto.Description,
                DateOfPublication = bookDto.DateOfPublication
            };
        }
    }
}
