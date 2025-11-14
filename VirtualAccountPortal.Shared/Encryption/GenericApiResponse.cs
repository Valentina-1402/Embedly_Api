namespace VirtualAccountPortal.Shared.Encryption
{
    public class GenericApiResponse<T>
    {
        public string message { get; set; }
        public string response { get; set; }
        public string responsedata { get; set; }
        public T data { get; set; }
    }
}