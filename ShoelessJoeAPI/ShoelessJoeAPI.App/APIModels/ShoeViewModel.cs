using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class ShoeViewModel
    {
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

        public List<SelectListItem> FootOptionDropDown {  get; set; }
        public List<SelectListItem> ShoeCollectionDropDown { get; set; }
    }
}
