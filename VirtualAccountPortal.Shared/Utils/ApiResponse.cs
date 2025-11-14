namespace VirtualAccountPortal.Shared.Utils
{
    public class ApiResponse<T>
    {
        public string Status { get; set; }
        public string Message { get; set; }
        public T Data { get; set; }
    }

    public class _Constants
    {
        public static readonly string _SUCCESS_ = "SUCCESS";
        public static readonly string _FAILED_ = "FAILED";
    }
}