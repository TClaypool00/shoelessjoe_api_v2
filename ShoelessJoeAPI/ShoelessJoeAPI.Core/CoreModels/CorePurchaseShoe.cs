using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CorePurchaseShoe represents the association between a purchase and a shoe. It contains properties for the purchase shoe ID, nickname, whether it is active, the date it was created, and navigation properties for the purchase and shoe it belongs to. It also contains a list of activities associated with the purchase shoe.
    /// </summary>
    public class CorePurchaseShoe : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _nickName;
        #endregion

        #region Public Properties
        public int PurchaseShoeId { get; set; }
        public string NickName
        {
            get
            {
                if (string.IsNullOrEmpty(_nickName))
                {
                    return string.Empty;
                }

                return _nickName.Trim();
            }
            set
            {
                _nickName = value;
            }
        }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public bool InPurchase { get; set; }
        public int PurchaseId { get; set; }
        public CorePurchase Purchase { get; set; }
        public int ShoeId { get; set; }
        public CoreShoe Shoe { get; set; }
        public string Message { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        #endregion
        #endregion
    }
}