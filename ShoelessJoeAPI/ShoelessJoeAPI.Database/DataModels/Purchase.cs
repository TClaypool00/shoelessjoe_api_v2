using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a purchase in the system, containing details such as nickname, active status, buyer information, purchase date, and relationships to activities, purchased shoes, and purchase messages.
    /// </summary>
    public class Purchase
    {
        #region Public Properties
        [Key]
        public int PurchaseId { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [MaxLength(255)]
        public string NicName { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int BuyerId { get; set; }
        public User Buyer { get; set; }

        public DateTime? DatePurchased { get; set; }

        #region Not Mapped
        [NotMapped]
        public int SellerId { get; set; }
        [NotMapped]
        public User Seller { get; set; }
        [NotMapped]
        public bool IsSeller { get; set; }

        [NotMapped]
        public List<File> Files { get; set; }
        #endregion

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<PurchaseShoe> PurchaseShoes { get; set; }
        public List<PurchaseMessage> PurchaseMessages { get; set; }
        #endregion
        #endregion
    }
}
