using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreFile : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _fileName;
        private string _description;
        #endregion

        #region Public Properties
        public int FileId { get; set; }
        public string FileName
        {
            get
            {
                if (string.IsNullOrEmpty(_fileName))
                {
                    return string.Empty;
                }

                return _fileName.Trim().ToLower();
            }
            set
            {
                _fileName = value;
            }
        }

        public string Description
        {
            get
            {
                if (string.IsNullOrEmpty(_description))
                {
                    return string.Empty;
                }
                return _description.Trim();
            }
            set
            {
                _description = value;
            }
        }

        public byte[] FileData { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsPrimaryPhoto { get; set; }
        public int? ShoeCollectionId { get; set; }
        public CoreShoeCollection ShoeCollection { get; set; }
        public int? PurchaseMessageId { get; set; }
        public CorePurchaseMessage PurchaseMessage { get; set; }

        public string Message { get; set; }
        #region Lists
        public List<CoreActivity> Activities { get; set; }
        #endregion
        #endregion
    }
}