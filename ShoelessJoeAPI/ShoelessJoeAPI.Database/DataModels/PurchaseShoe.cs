using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents the association between a purchase and a shoe, containing details such as nickname, active status, and relationships to the purchase, shoe, and activities involving the purchase of the shoe.
    /// </summary>
    public class PurchaseShoe
    {
        #region Public Properties
        [Key]
        public int PurchaseShoeId { get; set; }

        [Required]
        [MaxLength(255)]
        public string NicName { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int PurchaseId { get; set; }
        public Purchase Purchase { get; set; }

        [Required]
        public int ShoeId { get; set; }
        public Shoe Shoe { get; set; }

        #region Not Mapped
        [NotMapped]
        public bool InPurchase { get; set; }
        #endregion

        #region Lists
        public List<Activity> Activities { get; set; }
        #endregion
        #endregion
    }
}
