namespace ShoelessJoeAPI.DataAccess.CustomExceptions
{
    /// <summary>
    /// Custom exception for unauthorized access in the Shoeless Joe API. This exception is thrown when a user attempts to access a resource or perform an action without proper authentication or authorization.
    /// </summary>
    /// <param name="message"></param>
    public class ShoelessJoeUnauthroized(string message) : ApplicationException(message)
    {
    }
}
