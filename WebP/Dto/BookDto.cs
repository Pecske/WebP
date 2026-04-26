namespace WebP.Dto
{
    public class BookDto
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        public string? Author { get; set; }

        public string? Description { get; set; }

        public DateTime? DateOfPublication { get; set; }

        public bool? IsBorrowed { get; set; }

    }
}
