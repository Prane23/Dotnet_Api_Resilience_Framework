namespace Error_Handling.Models
{
    public class ApiError
    {
        public string Code { get; set; }
        public string Message { get; set; }
        public string TraceId { get; set; }
    }
}
