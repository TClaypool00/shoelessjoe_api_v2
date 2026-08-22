using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// ShoeCollectionViewModel represents a Shoe Collection. It contains properties for the Shoe Collection's nickname, whether it is active, the date it was created. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application to reduce code redundency.
    /// </summary>
    public class ShoeCollectionViewModel : ICoreModel, ICoreMessage
    {
        #region Public Properties
        [NumberMustBeZero]
        public int ShoeCollectionId { get; set; }

        [ShoelessJoeMaxLength]
        public string NickName { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }

        [ShoelessJoeRequired]
        public int ModelId { get; set; }
        public string ModelName { get; set; }
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public int UserId { get; set; }
        public string UserDisplayName { get; set; }
        public string Message { get; set; }
        public bool IsEditable { get; set; }
        public int? PurchaseId { get; set; }

        public FileViewModel PrimaryPhoto { get; set; }

        #region Lists
        public List<ShoeViewModel> Shoes { get; set; }
        public List<FileViewModel> Files { get; set; }
        public List<ManufacturerViewModel> ManufacturerDropDownList { get; set; }
        public List<SelectListItem> ModelDropDownList { get; set; }
        #endregion
        #endregion
    }
}
