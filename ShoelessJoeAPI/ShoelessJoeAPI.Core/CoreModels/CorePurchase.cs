using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CorePurchase represents a purchase made by a buyer from a seller. It contains properties for the purchase ID, whether it is active, the date it was created, the nickname of the purchase, navigation properties for the buyer and seller, the date of purchase, and a message associated with the purchase. It also contains lists of activities, purchase shoes, and purchase messages associated with the purchase.
    /// </summary>
    public class CorePurchase : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _nickName;
        #endregion

        #region Public Properties
        public int PurchaseId { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }

        public string NickName
        {
            get
            {
                if (string.IsNullOrEmpty(_nickName))
                {
                    return null;
                }
                return _nickName.Trim();
            }
            set
            {
                _nickName = value;
            }
        }

        public int BuyerId { get; set; }
        public CoreUser Buyer { get; set; }

        public int SellerId { get; set; }
        public CoreUser Seller { get; set; }

        public DateTime? DatePurchased { get; set; }
        public string Message { get; set; }
        public bool IsSeller { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CorePurchaseShoe> PurchaseShoes { get; set; }
        public List<CorePurchaseMessage> PurchaseMessages { get; set; }
        public List<CoreFile> Files { get; set; }
        #endregion
        #endregion
    }
}