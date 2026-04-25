using WebP.Dto;

namespace WebP.Controllers
{
    internal static class ControllerHelper
    {
        internal static async Task<TransferObject<T>> Wrap<T>(Func<Task<T>> func, Pagination? pagInfo = null) where T : new()
        {
            try
            {
                var result = await func();
                return new TransferObject<T>
                {
                    Paging = (pagInfo == null) ? new Pagination() : pagInfo,
                    Data = result
                };
            }
            catch (Exception ex)
            {
                return new TransferObject<T>
                {
                    Errors = new List<string> { ex.Message }
                };
            }
        }
    }
}
