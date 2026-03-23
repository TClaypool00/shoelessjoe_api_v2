using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.App.APIModels.Interfaces;
using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// ModelViewModel represents a model for a shoe. It contains properties for the model's name, whether it is active, the date it was created.. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application to reduce code redundency.
    /// </summary>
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
