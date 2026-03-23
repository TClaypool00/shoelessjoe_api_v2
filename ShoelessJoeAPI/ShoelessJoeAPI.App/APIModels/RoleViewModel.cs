using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// RoleViewModel represents a role. It contains properties for the Role's Name, whether it is active, the date it was created. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application to reduce code redundency.
    /// </summary>
    public class RoleViewModel : ICoreModel, ICoreMessage
    {
        #region Public Properties
        [Display(Name = "Role Id")]
        [NumberMustBeZero]
        public int RoleId { get; set; }

        [Display(Name = "Role Name")]
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string RoleName { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }

        public bool Selected { get; set; }
        public DateTime DateCreated { get; set; }
        public string Message { get; set; }
        #endregion
    }
}
