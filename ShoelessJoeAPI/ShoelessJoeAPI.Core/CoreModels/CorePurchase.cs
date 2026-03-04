using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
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

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CorePurchaseShoe> PurchaseShoes { get; set; }
        public List<CorePurchaseMessage> PurchaseMessages { get; set; }
        #endregion
        #endregion
    }
}