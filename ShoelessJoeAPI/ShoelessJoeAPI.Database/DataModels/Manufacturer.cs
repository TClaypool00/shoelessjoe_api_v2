using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class Manufacturer
    {
        #region Public Properties
        [Key]
        public int ManufacturerId { get; set; }

        [Required]
        [MaxLength(255)]
        public string ManufacturerName { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<Model> Models { get; set; }
        #endregion
        #endregion
    }
}
