namespace ShoelessJoeAPI.Core.Parameters
{
    public class PurchaseShoeParameters : BaseParameters
    {
        #region Public Properties
        public int? UserId { get; set; }
        public int? ShoeId { get; set; }
        public int? PurchaseId { get; set; }
        #endregion
    }
}
