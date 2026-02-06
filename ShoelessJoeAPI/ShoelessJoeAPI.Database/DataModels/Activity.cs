using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class Activity
    {
        [Key]
        public int ActivityId { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime CreatedAt { get; set; }

        public int? UserId { get; set; }
        public User User { get; set; }

        public List<DescriptionItem> DescriptionItems { get; set; }
    }
}
