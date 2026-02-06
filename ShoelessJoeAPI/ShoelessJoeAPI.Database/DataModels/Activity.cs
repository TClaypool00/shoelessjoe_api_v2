using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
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
