using ShoelessJoeAPI.App.App_Code.DataValidations;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class RoleViewModel
    {
        public int RoleId { get; set; }

        [Display(Name = "Role Name")]
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string RoleName { get; set; }

        public bool Selected { get; set; }
    }
}
