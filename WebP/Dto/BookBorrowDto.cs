namespace WebP.Dto
{
    public class BookBorrowDto
    {
        public int Id { get; set; }
        //public UserDto? User { get; set; }
        public int? UserId { get; set; }
        public int? BookCount { get; set; }
        public BorrowInfoDto BorrowedBook { get; set; }

        public BookBorrowDto()
        {
            //User = new UserDto();
        }
    }
}
