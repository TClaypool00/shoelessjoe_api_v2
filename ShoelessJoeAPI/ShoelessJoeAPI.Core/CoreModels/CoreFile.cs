using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreFile : ICoreModel
    {
        #region Public Properties
        public int FileId { get; set; }
        public string FileName { get; set; }
        public string Description { get; set; }
        public byte[] FileData { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsPrimaryPhoto { get; set; }
        public int? ShoeCollectionId { get; set; }
        public CoreShoeCollection ShoeCollection { get; set; }
        public int? PurchaseMessageId { get; set; }
        public CorePurchaseMessage PurchaseMessage { get; set; }
        #region Lists
        public List<CoreActivity> Activities { get; set; }
        #endregion
        #endregion
    }
}