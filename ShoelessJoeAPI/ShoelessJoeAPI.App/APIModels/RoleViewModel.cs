using ShoelessJoeAPI.App.App_Code.DataValidations;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class RoleViewModel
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
    }
}
