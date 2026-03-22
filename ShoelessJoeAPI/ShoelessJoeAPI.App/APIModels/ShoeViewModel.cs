using Microsoft.AspNetCore.Mvc.Rendering;

namespace ShoelessJoeAPI.App.APIModels
{
    public class ShoeViewModel
    {
        public int ShoeId { get; set; }
        public decimal Size { get; set; }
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
