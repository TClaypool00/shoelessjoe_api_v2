using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CorePurchase : ICoreModel, ICoreMessage
    {
        #region Public Properties
        public int PurchaseId { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }

        public int BuyerId { get; set; }
        public CoreUser Buyer { get; set; }

        public int SellerId { get; set; }
        public CoreUser Seller { get; set; }

        public DateTime? DatePurchased { get; set; }
        public string Message { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CorePurchaseShoe> PurchaseShoes { get; set; }
        public List<CorePurchaseMessage> PurchaseMessages { get; set; }
        #endregion
        #endregion
    }
}