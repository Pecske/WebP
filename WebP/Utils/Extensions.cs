using WebP.Domains;
using WebP.Dto;

namespace WebP.Utils
{
    public static class Extensions
    {

        public static BookDto ToBookDto(this Book book)
        {
            return (book == null) ? new BookDto() : new BookDto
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
            return (bookDto == null) ? new Book() : new Book
            {
                Id = bookDto.Id,
                Title = bookDto.Title,
                Author = bookDto.Author,
                Description = bookDto.Description,
                DateOfPublication = bookDto.DateOfPublication
            };
        }

        public static UserDto ToUserDto(this User user)
        {
            return (user == null) ? new UserDto() : new UserDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Password = user.Password,
                DateOfBirth = user.DateOfBirth
            };
        }

        public static User ToUser(this UserDto userDto)
        {
            return (userDto == null) ? new User() : new User
            {
                Id = userDto.Id,
                Name = userDto.Name,
                Email = userDto.Email,
                Password = userDto.Password,
                DateOfBirth = userDto.DateOfBirth
            };
        }

        public static Role ToRole(this RoleDto roleDto)
        {
            return (roleDto == null) ? new Role() : new Role
            {
                Id = roleDto.Id,
                Name = roleDto.Name
            };
        }

        public static RoleDto ToRoleDto(this Role role)
        {
            return (role == null) ? new RoleDto() : new RoleDto
            {
                Id = role.Id,
                Name = role.Name
            };
        }
    }
}
