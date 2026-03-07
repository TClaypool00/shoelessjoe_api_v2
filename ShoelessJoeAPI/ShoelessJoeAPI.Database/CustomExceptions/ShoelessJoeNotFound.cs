namespace ShoelessJoeAPI.DataAccess.CustomExceptions
{
    /// <summary>
    /// Custom exception for not found resources in the Shoeless Joe API. This exception is thrown when a requested resource, such as a player, team, or game, cannot be found in the database.
    /// </summary>
    /// <param name="message"></param>
    public class ShoelessJoeNotFound(string message) : ApplicationException(message)
    {
    }
}
