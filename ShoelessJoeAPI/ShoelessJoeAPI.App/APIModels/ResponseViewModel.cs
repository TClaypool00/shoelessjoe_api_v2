namespace ShoelessJoeAPI.App.APIModels
{
    public class ResponseViewModel(string message, int statusCode)
    {
        public string Message { get; set; } = message;
        public int StatusCode { get; set; } = statusCode;
    }
}
