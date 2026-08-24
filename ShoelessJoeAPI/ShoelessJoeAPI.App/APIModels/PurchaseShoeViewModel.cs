using ShoelessJoeAPI.App.APIModels.Interfaces;
using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// PurchaseShoeViewModel represents a shoe for purchase. It contains properties for the PurchaseShoe's nickname, whether it is active, the date it was created. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application to reduce code redundency.
    /// </summary>
    public class PurchaseShoeViewModel : ICoreModel, ICoreMessage, IInPurchase
    {
        #region Public Properties
        [NumberMustBeZero]
        public int PurchaseShoeId { get; set; }

        [ShoelessJoeMaxLength]
        public string NickName { get; set; }

        public bool IsActive { get; set; }
        public bool InPurchase { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }
        public int PurchaseId { get; set; }
        public int ShoeId { get; set; }

        public string Message { get; set; }
        #endregion
    }
}
