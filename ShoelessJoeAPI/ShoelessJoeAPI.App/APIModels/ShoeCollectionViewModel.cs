using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class ShoeCollectionViewModel
    {
        [NumberMustBeZero]
        public int ShoeCollectionId { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string NickName { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }

        [ShoelessJoeRequired]
        public int ModelId { get; set; }
        public string ModelName { get; set; }
        public int UserId { get; set; }
        public string UserDisplayName { get; set; }
        public string Message { get; set; }

        public List<ShoeViewModel> ShoeViewModels { get; set; }
        public List<FileViewModel> Files { get; set; }
        public List<SelectListItem> ManufacturerDropDownList { get; set; }
        public List<SelectListItem> ModelDropDownList { get; set; }
    }
}
