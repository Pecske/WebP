namespace WebP.Dto
{
    public class TransferObject<T> where T : new()
    {
        public Pagination Paging { get; set; }

        public List<ErrorObject> Errors { get; set; }

        public T Data { get; set; }
        public TransferObject()
        {
            Paging = new Pagination();
            Data = new T();
            Errors = new List<ErrorObject>();
        }
    }
}
