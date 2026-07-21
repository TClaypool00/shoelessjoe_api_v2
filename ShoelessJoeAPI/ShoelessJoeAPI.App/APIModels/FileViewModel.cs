using ShoelessJoeAPI.App.App_Code.DataValidations;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// FileViewModel represents a File for either shoe collection or purchase message. It contains properties for the file's Description, whether it is active, the date it was created. It also implements the ICoreModel and ICoreMessage interfaces for consistency across API models in the application.
    /// </summary>
    public class FileViewModel : ICoreModel, ICoreMessage
    {
        #region Public Properties
        [NumberMustBeZero]
        public int FileId { get; set; }

        [ShoelessJoeRequired(true)]
        public IFormFile File { get; set; }

        [ShoelessJoeMaxLength]
        public string Description { get; set; }
        public bool IsActive { get; set; }
        [Display(Name = "Primary Photo")]
        public bool IsPrimaryPhoto { get; set; }
        public string ContentType { get; set; }
        public double FileSize { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
        public string ImageURL { get; set; }

        [Display(Name = "Date Created")]
        public DateTime DateCreated { get; set; }
        public string Message {  get; set; }
        public int? ShoeCollectionId { get; set; }
        public int? PurchaseMessageId { get; set; }
        #endregion
    }
}
