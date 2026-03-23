namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// ResponseViewModel represents a response the API can return.
    /// </summary>
    /// <param name="message"></param>
    /// <param name="statusCode"></param>
    public class ResponseViewModel(string message, int statusCode)
    {
        #region Public Properties
        public string Message { get; set; } = message;
        public int StatusCode { get; set; } = statusCode;
        #endregion
    }
}
