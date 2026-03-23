using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class PurchaseShoeViewModel : ICoreModel, ICoreMessage
    {
        [NumberMustBeZero]
        public int PurchaseShoeId { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string NickName { get; set; }

        public bool IsActive { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }
        public int PurchaseId { get; set; }
        public int ShoeId { get; set; }

        public string Message { get; set; }
    }
}
