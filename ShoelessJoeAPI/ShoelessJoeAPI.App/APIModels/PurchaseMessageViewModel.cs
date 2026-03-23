using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    public class PurchaseMessageViewModel : ICoreModel, ICoreMessage
    {
        [NumberMustBeZero]
        public int PurchaseMessageId { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength(5000)]
        public string Text { get; set; }

        public bool IsActive { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }
        public int PurchaseId { get; set; }
        public int SenderId { get; set; }
        public string SenderDisplayName { get; set; }
        public string Message { get; set; }

        public List<FileViewModel> Files { get; set; }
    }
}
