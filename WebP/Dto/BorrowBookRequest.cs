namespace WebP.Dto
{
    public class BorrowBookRequest
    {
        public int UserId { get; set; }
        public BorrowInfo BorrowedBook { get; set; }
    }

    public struct BorrowInfo
    {
        public int BookId { get; set; }
        public string ReturnDate { get; set; }
    }
}
