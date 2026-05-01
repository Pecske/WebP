using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi;
using Microsoft.OpenApi.Models;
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
                DateOfBirth = user.DateOfBirth,
                BookCount = user.BookCount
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
                DateOfBirth = userDto.DateOfBirth,
                BookCount = userDto.BookCount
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

        public static BookBorrowDto ToBookBorrowDto(this List<BookBorrow> borrowedBooks)
        {
            var user = borrowedBooks.FirstOrDefault()?.User;
            var dto = new BookBorrowDto() { User = user?.ToUserDto() };
            foreach (var item in borrowedBooks)
            {
                dto.BorrowedBooks.Add(new BorrowInfoDto
                {
                    Book = item.Book.ToBookDto(),
                    BorrowDate = item.BorrowDate,
                    ReturnDate = item.ReturnDate
                });
            }
            return dto;
        }

        public static List<BookBorrow> ToBookBorrow(this BookBorrowDto bookBorrowDto)
        {
            var user = bookBorrowDto.User.ToUser();
            List<BookBorrow> results = new();
            foreach (var borrowInfo in bookBorrowDto.BorrowedBooks)
            {
                results.Add(new BookBorrow
                {
                    User = user,
                    Book = borrowInfo.Book.ToBook(),
                    BorrowDate = borrowInfo.BorrowDate,
                    ReturnDate = borrowInfo.ReturnDate
                });
            }
            return results;
        }

        public static IServiceCollection AddSwaggerOption(this IServiceCollection services)
        {
            services.AddSwaggerGen(option =>
            {
                var securityScheme = new OpenApiSecurityScheme()
                {
                    Name = "JWT Auth",
                    Description = "Enter JWT token",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = JwtBearerDefaults.AuthenticationScheme,
                    BearerFormat = "JWT"
                };
                option.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
                option.AddSecurityRequirement(new OpenApiSecurityRequirement
                    {
                        {
                            new OpenApiSecurityScheme
                            {
                                Reference = new OpenApiReference
                                {
                                    Type = ReferenceType.SecurityScheme,
                                    Id = JwtBearerDefaults.AuthenticationScheme
                                }
                            },
                            Array.Empty<string>()
                        }
                    });
            });
            return services;
        }
    }
}
