using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class PurchaseMessage
    {
        #region Public Properties
        [Key]
        public int PurchaseMessageId { get; set; }

        [Required]
        [MaxLength(5000)]
        public string Message { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int PurchaseId { get; set; }
        public Purchase Purchase { get; set; }

        [Required]
        public int SenderId { get; set; }
        public User Sender { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<File> Files { get; set; }
        #endregion
        #endregion
    }
}
