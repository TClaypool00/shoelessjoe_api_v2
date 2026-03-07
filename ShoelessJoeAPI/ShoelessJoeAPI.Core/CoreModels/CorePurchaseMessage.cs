using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CorePurchaseMessage represents a message associated with a purchase. It contains properties for the purchase message ID, text, whether it is active, the date it was created, and navigation properties for the purchase and sender. It also contains a list of activities and files associated with the purchase message.
    /// </summary>
    public class CorePurchaseMessage : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _text;
        #endregion

        #region Public Properties
        public int PurchaseMessageId { get; set; }
        public string Text
        {
            get
            {
                if (string.IsNullOrEmpty(_text))
                {
                    return string.Empty;
                }

                return _text.Trim();
            }
            set
            {
                _text = value;
            }
        }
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