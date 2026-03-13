using ShoelessJoeAPI.App.APIModels.Interfaces;
using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// ManufacturerViewModel represents a foot option for a shoe. It contains properties for the foot option's name, whether it is active, the date it was created.. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application, and also IManufacturerData to reduce code redundency.
    /// </summary>
    public class ManufacturerViewModel : ICoreModel, ICoreMessage, IManufacturerData
    {
        #region Public Properties
        [Display(Name = "Manufacturer Id")]
        [NumberMustBeZero]
        public int ManufacturerId { get; set; }

        [Display(Name = "Manufacturer Name")]
        [ShoelessJoeMaxLength]
        [ShoelessJoeRequired]
        public string ManufacturerName { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public string Message { get; set; }
        #endregion
    }
}
