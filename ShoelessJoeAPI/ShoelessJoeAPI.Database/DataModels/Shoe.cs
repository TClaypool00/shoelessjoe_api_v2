using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents a shoe owned by a user, containing details such as nickname, size, associated foot option, and relationships to activities and purchases involving the shoe.
    /// </summary>
    public class Shoe
    {
        #region Public Properties
        [Key]
        public int ShoeId { get; set; }

        [Required]
        [MaxLength(255)]
        public string NickName { get; set; }

        [Required]
        [Precision(2, 1)]
        public decimal Size { get; set; }

        [Required]
        public bool IsActive { get; set; }

        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime DateCreated { get; set; }

        [Required]
        public int FootOptionId { get; set; }
        public FootOption FootOption { get; set; }

        [Required]
        public int ShoeCollectionId { get; set; }
        public ShoeCollection ShoeCollection { get; set; }

        #region Lists
        public List<Activity> Activities { get; set; }
        public List<PurchaseShoe> PurchaseShoes { get; set; }

        #region Not Mapped
        [NotMapped]
        public List<SelectListItem> FootOptionDropDown {  get; set; }
        [NotMapped]
        public List<SelectListItem> ShoeCollectionDropDown { get; set; }
        #endregion
        #endregion
        #endregion
    }
}
