namespace WebP.Dto
{
    public class TransferObject<T> where T : class, new()
    {
        public Pagination Paging { get; set; }

        public List<string> Errors { get; set; }

        public T Data { get; set; }
        public TransferObject()
        {
            Paging = new Pagination();
            Data = new T();
            Errors = new List<string>();
        }
    }
}
