using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreFile represents a file associated with a shoe collection or purchase message. It contains properties for the file name, description, file data, whether it is active, the date it was created, and navigation properties for the shoe collection and purchase message it belongs to. It also implements the ICoreModel and ICoreMessage interfaces for consistency across core models in the application.
    /// </summary>
    public class CoreFile : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _fileName;
        private string _description;
        private string _contentType;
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

        public string ContentType
        {
            get
            {
                if (string.IsNullOrEmpty(_contentType))
                {
                    return string.Empty;
                }

                return _contentType.Trim();
            }
            set
            {
                _contentType = value;
            }
        }
        public double FileSize { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public string ImageURL { get; set; }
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