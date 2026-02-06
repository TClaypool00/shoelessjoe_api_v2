namespace ShoelessJoeAPI.DataAccess.CustomExceptions
{
    public class ShoelessJoeNotFound(string message) : ApplicationException(message)
    {
    }
}
