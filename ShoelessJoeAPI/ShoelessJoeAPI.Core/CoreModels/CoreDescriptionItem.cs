namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreDescriptionItem represents a description item associated with an activity. It contains properties for the description item ID, description text, and navigation properties for the activity it belongs to. This class is used to provide additional details or information about a specific activity in the shoe collection or purchase process.
    /// </summary>
    public class CoreDescriptionItem
    {
        #region Public Properties
        public int DescriptionItemId { get; set; }
        public string Description { get; set; }
        public int ActivityId { get; set; }
        public CoreActivity Activity { get; set; }
        #endregion
    }
}
