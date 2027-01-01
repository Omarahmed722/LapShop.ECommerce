using Azure;

namespace LapShop.ModelVM
{
    public class ApiResponse
    {
        public object Data { get; set; }
        public object Errors { get; set; }
        public string StatusCode { get; set; }
    }
}
