using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CorePurchaseMessage : ICoreModel, ICoreMessage
    {
        #region Public Properties
        public int PurchaseMessageId { get; set; }
        public string Text { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public int PurchaseId { get; set; }
        public CorePurchase Purchase { get; set; }
        public int SenderId { get; set; }
        public CoreUser Sender { get; set; }

        public string Message { get; set; }
        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreFile> Files { get; set; }
        #endregion
        #endregion
    }
}