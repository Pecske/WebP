namespace WebP.Domains
{
    public class Book : EntityBase
    {
        public string? Title { get; set; }

        public string? Author { get; set; }

        public string? Description { get; set; }

        public DateTime? DateOfPublication { get; set; }

    }
}
