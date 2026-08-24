namespace ShoelessJoeAPI.Core.Parameters
{
    public class PurchaseParameters : BaseParameters
    {
        #region Public Properties
        public int? BuyerId { get; set; }
        public int? SellerId { get; set; }
        public int? ShoeCollectionId { get; set; }
        public DateTime? DatePurchased { get; set; }
        public bool? Purchased { get; set; }
        #endregion
    }
}
