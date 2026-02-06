namespace ShoelessJoeAPI.DataAccess.CustomExceptions
{
    public class ShoelessJoeUnauthroized(string message) : ApplicationException(message)
    {
    }
}
