using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a file associated with a shoe collection or purchase message, containing details such as file name, description, binary data, and relationships to activities, shoe collections, and purchase messages.
    /// </summary>
    public class File
    {
        #region Public Properties
        [Key]
        public int FileId { get; set; }

        [Required]
        [MaxLength(255)]
        public string FileName { get; set; }

        [Required]
        [MaxLength(5000)]
        public string Description { get; set; }

        [Required]
        //TODO: Possibly restrict file types and size in the future
        public byte[] FileData { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public bool IsPrimaryPhoto { get; set; }

        [Required]
        [MaxLength(255)]
        public string ContentType { get; set; }

        [Required]
        public double FileSize { get; set; }

        [Required]
        public double Width { get; set; }

        [Required]
        public double Height { get; set; }

        [NotMapped]
        public string ImageURL { get; set; }

        public int? ShoeCollectionId { get; set; }
        public ShoeCollection ShoeCollection { get; set; }

        public int? PurchaseMessageId { get; set; }
        public PurchaseMessage PurchaseMessage { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        #endregion
        #endregion
    }
}
