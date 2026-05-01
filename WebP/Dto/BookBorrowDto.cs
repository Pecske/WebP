namespace WebP.Dto
{
    public class BookBorrowDto
    {
        public int Id { get; set; }
        public UserDto? User { get; set; }
        public List<BorrowInfoDto> BorrowedBooks { get; set; }

        public BookBorrowDto()
        {
            User = new UserDto();
            BorrowedBooks = new List<BorrowInfoDto>();
        }
    }
}
