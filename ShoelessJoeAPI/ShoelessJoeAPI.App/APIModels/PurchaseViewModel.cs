using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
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
        //TODO: Add Purchase shoes and purchase messages
        #endregion
    }
}
