namespace ShoelessJoeAPI.Core.Parameters
{
    public class FileParameters : BaseParameters
    {
        #region Public Properties
        public int? ShoeCollectionId { get; set; }
        public bool? IsPrimaryPhoto { get; set; }
        public int? PurchaseMessageId { get; set; }
        #endregion
    }
}
