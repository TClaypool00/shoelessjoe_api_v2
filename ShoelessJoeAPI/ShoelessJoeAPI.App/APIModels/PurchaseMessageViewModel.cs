using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// PurchaseMessageViewModel represents a message for purchase. It contains properties for the PurchaseMessage's text, whether it is active, the date it was created.. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application to reduce code redundency.
    /// </summary>
    public class PurchaseMessageViewModel : ICoreModel, ICoreMessage
    {
        #region Public Properties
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

        #region Lists
        public List<FileViewModel> Files { get; set; }
        #endregion
        #endregion
    }
}
