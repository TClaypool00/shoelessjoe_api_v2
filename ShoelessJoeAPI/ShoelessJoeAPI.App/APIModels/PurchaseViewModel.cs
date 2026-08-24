using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// PurchaseViewModel represents a Purchase. It contains properties for the purchase's nickname, whether it is active, the date it was created. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application.
    /// </summary>
    public class PurchaseViewModel : ICoreModel, ICoreMessage
    {
        #region Public Properties
        [NumberMustBeZero]
        public int PurchaseId { get; set; }
        public bool IsActive { get; set; }
        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }
        public int BuyerId { get; set; }
        public string BuyerDisplayName { get; set; }
        public int SellerId { get; set; }
        public string SellerDisplayName { get; set; }
        public string NickName { get; set; }
        [Display(Name = "Date Purchased")]
        public DateTime? DatePurchased { get; set; }
        public string Message { get; set; }
        public bool IsSeller { get; set; }

        #region Lists
        public List<PurchaseShoeViewModel> PurchaseShoes { get; set; }
        public List<PurchaseMessageViewModel> PurchaseMessages { get; set; }
        public List<FileViewModel> Files { get; set; }
        #endregion
        #endregion
    }
}
