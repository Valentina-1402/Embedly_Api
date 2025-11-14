namespace VirtualAccountPortal.Shared.Constants
{
    public struct CustomResponseMsg
    {
        public const string Ok = "Successful";
        public const string InternalServer = "Something went wrong";
        public const string Conflict = "Duplicate request";
        public const string Unathorized = "Unathorized";
        public const string ValidationError = "One or more validation error occurred!";
    }
}