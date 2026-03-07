using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a shoe model, including its name, active status, creation date, and relationships to the manufacturer, activities, and shoe collections that feature this model.
    /// </summary>
    public class Model
    {
        #region Public Properties
        [Key]
        public int ModelId { get; set; }

        [Required]
        [MaxLength(255)]
        public string Name { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int ManufacturerId { get; set; }
        public Manufacturer Manufacturer { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<ShoeCollection> ShoeCollections { get; set; }
        #endregion
        #endregion
    }
}
