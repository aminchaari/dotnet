namespace AspCoreFirstApp.Services
{
    public class RentResult
    {
        public bool Success { get; }
        public string Message { get; }

        public RentResult(bool success, string message)
        {
            Success = success;
            Message = message;
        }
    }
}