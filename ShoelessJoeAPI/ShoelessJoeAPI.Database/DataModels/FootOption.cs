using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a foot option, which can be associated with shoes and activities. It contains properties such as name, active status, creation date, and relationships to activities and shoes that utilize this foot option.
    /// </summary>
    public class FootOption
    {
        #region Public Properties
        [Key]
        public int FootOptionId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<Shoe> Shoes { get; set; }
        #endregion
        #endregion
    }
}
