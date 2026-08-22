using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreShoeCollection represents a collection of shoes owned by a user. It contains properties for the shoe collection's nickname, whether it is active, the date it was created, and navigation properties for the model and user it belongs to. It also contains lists of activities, files, and shoes associated with the shoe collection.
    /// </summary>
    public class CoreShoeCollection : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _nickName;
        #endregion

        #region Public Properties
        public int ShoeCollectionId { get; set; }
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
        public int ModelId { get; set; }
        public CoreModel Model { get; set; }
        public int UserId { get; set; }
        public CoreUser User { get; set; }
        public string Message { get; set; }
        public CoreFile PrimaryPicture { get; set; }
        public bool IsEditable { get; set; }
        public int? PurchaseId { get; set; }
        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreFile> Files { get; set; }
        public List<CoreShoe> Shoes { get; set; }
        public List<CoreManufacturer> ManufacturerDropDownList { get; set; }
        public List<SelectListItem> ModelDropDownList { get; set; }
        #endregion
        #endregion
    }
}
