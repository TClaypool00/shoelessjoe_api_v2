namespace ShoelessJoeAPI.Core.Parameters
{
    public class PurchaseMessageParameters : BaseParameters
    {
        #region Public Properties
        public int? SenderId { get; set; }
        public int? PurchaseId { get; set; }
        #endregion
    }
}
