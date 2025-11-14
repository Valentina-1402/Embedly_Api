namespace VirtualAccountPortal.Shared.Exceptions
{
    public class CustomException : ApplicationException
    {
        public CustomException(string message = "An expected error occurred, try again later.") : base(message)
        {
        }
    }
}