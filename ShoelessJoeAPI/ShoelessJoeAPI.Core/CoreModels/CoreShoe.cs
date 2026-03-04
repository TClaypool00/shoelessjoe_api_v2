using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreShoe : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _nickName;
        #endregion

        #region Public Properties
        public int ShoeId { get; set; }
        public decimal Size { get; set; }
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
        public int FootOptionId { get; set; }
        public CoreFootOption FootOption { get; set; }
        public int ShoeCollectionId { get; set; }
        public CoreShoeCollection ShoeCollection { get; set; }

        public string Message { get; set; }
        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CorePurchaseShoe> PurchaseShoes { get; set; }
        #endregion
        #endregion
    }
}
