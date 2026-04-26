namespace WebP.Dto
{
    public class BorrowInfoDto
    {
        public BookDto Book { get; set; } = new BookDto();
        public DateTime? BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
