using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// ShoeViewModel represents a Shoe. It contains properties for the Shoe's nickname, whether it is active, the date it was created. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application to reduce code redundency.
    /// </summary>
    public class ShoeViewModel : ICoreModel, ICoreMessage
    {
        #region Public Properties
        [NumberMustBeZero]
        public int ShoeId { get; set; }

        [ShoelessJoeRequired]
        public decimal Size { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string NickName { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public string Message { get; set; }
        public int FootOptionId { get; set; }
        public string FootOptionName { get; set; }
        public int ShoeCollectionId { get; set; }
        public string ShoeCollectionNickName { get; set; }

        #region Lists
        public List<SelectListItem> FootOptionDropDown { get; set; }
        public List<SelectListItem> ShoeCollectionDropDown { get; set; }
        #endregion
        #endregion
    }
}
