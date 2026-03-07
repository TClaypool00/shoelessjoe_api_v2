using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a single item in the description of an activity. This allows for more structured and detailed descriptions of activities, which can be useful for tracking specific changes or actions taken by users.
    /// </summary>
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
