using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CorePurchaseShoe : ICoreModel, ICoreMessage
    {
        #region Public Properties
        public int PurchaseShoeId { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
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