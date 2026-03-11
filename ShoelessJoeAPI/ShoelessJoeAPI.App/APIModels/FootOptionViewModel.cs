using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// ApiFootOption represents a foot option for a shoe. It contains properties for the foot option's name, whether it is active, the date it was created, and lists of activities and shoes associated with the foot option. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application.
    /// </summary>
    public class FootOptionViewModel : ICoreModel, ICoreMessage
    {
        #region Public Properties
        [Display(Name = "Foot Option Id")]
        [NumberMustBeZero]
        public int FootOptionId { get; set; }

        [Display(Name = "Foot Option Name")]
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string Name { get; set; }
        public string Message { get; set; }

        [Display(Name = "Is Active")]
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        #endregion
    }
}
