using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.App.APIModels.Interfaces;
using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class ModelViewModel : ICoreModel, ICoreMessage, IManufacturerData
    {
        #region Public Properties

        [Display(Name = "Model Id")]
        [NumberMustBeZero]
        public int ModelId { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string Name { get; set; }

        public string Message { get; set; }

        [Display(Name = "Is Active")]

        public bool IsActive { get; set; }

        [Display(Name = "Date Created")]

        public DateTime DateCreated { get; set; }

        [Display(Name = "Manufacturer Id")]
        [ShoelessJoeRequired]
        public int ManufacturerId {  get; set; }

        [Display(Name = "Manufacturer Name")]
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string ManufacturerName { get; set; }

        public List<SelectListItem> ManufacturerDropdownItems {  get; set; }
        #endregion
    }
}
