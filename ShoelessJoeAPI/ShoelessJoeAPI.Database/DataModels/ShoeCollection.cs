using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    public class ShoeCollection
    {
        #region Public Properties
        [Key]
        public int ShoeCollectionId { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int ModelId { get; set; }
        public Model Model { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<File> Files { get; set; }
        public List<Shoe> Shoes { get; set; }
        #endregion
        #endregion

    }
}
