using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class RoleViewModel : ICoreModel, ICoreMessage
    {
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
    }
}
