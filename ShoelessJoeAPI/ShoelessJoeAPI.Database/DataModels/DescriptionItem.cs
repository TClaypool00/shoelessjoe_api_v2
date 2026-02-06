using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class DescriptionItem
    {
        [Key]
        public int DescriptionItemId { get; set; }

        [Required]
        [MaxLength(5000)]
        public string Description { get; set; }

        [Required]
        public int ActivityId { get; set; }
        public Activity Activity { get; set; }
    }
}
