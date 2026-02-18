namespace ShoelessJoeAPI.Core.CoreModels
{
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
