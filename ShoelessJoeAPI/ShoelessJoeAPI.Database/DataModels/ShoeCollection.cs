using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a shoe collection owned by a user, containing details such as nickname, associated model, and relationships to activities, files, and shoes within the collection.
    /// </summary>
    public class ShoeCollection
    {
        #region Public Properties
        [Key]
        public int ShoeCollectionId { get; set; }

        [Required]
        [MaxLength(255)]
        public string NickName { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int ModelId { get; set; }
        public Model Model { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        #region Not Mapped
        [NotMapped]
        public bool IsEditable { get; set; }

        [NotMapped]
        public int ShoeCount { get; set; }
        [NotMapped]
        public File PrimaryPicture { get; set; }

        [NotMapped]
        public int? PurchaseId { get; set; }
        #endregion

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<File> Files { get; set; }
        public List<Shoe> Shoes { get; set; }

        #region Not Mapped
        [NotMapped]
        public List<Manufacturer> ManufacturerDropDownList { get; set; }
        [NotMapped]
        public List<SelectListItem> ModelDropDownList { get; set; }
        #endregion
        #endregion
        #endregion

    }
}
