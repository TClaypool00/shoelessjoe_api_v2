using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents an activity in the system, which can be associated with various entities such as users, roles, shoe collections, shoes, foot options, models, manufacturers, purchases, purchase shoes, purchase messages, files, and user roles. Each activity has a creation date and can have a description that is not mapped to the database. The activity serves as a log of actions taken on these entities within the application.
    /// </summary>
    public class Activity
    {
        #region Public Properties
        [Key]
        public int ActivityId { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime CreatedAt { get; set; }

        public int? UserId { get; set; }
        public User User { get; set; }

        public int? RoleId { get; set; }
        public Role Role { get; set; }

        public int? ShoeCollectionId { get; set; }
        public ShoeCollection ShoeCollection { get; set; }

        public int? ShoeId { get; set; }
        public Shoe Shoe { get; set; }

        public int? FootOptionId { get; set; }
        public FootOption FootOption { get; set; }

        public int? ModelId { get; set; }
        public Model Model { get; set; }

        public int? ManufacturerId { get; set; }
        public Manufacturer Manufacturer { get; set; }

        public int? PurchaseId { get; set; }
        public Purchase Purchase { get; set; }

        public int? PurchaseShoeId { get; set; }
        public PurchaseShoe PurchaseShoe { get; set; }

        public int? PurchaseMessageId { get; set; }
        public PurchaseMessage PurchaseMessage { get; set; }

        public int? FileId { get; set; }
        public File File { get; set; }

        public int? UserRoleId { get; set; }
        public UserRole UserRole { get; set; }

        #region Not Mapped
        [NotMapped]
        public string Description { get; set; }
        #endregion

        #region Lists
        public List<DescriptionItem> DescriptionItems { get; set; }
        #endregion
        #endregion
    }
}
