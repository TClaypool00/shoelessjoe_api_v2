using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreModel : ICoreModel
    {
        #region Public Properties
        public int ModelId { get; set; }

        public string Name { get; set; }

        public bool IsActive { get; set; }

        public DateTime DateCreated { get; set; }

        public int ManufacturerId { get; set; }
        public CoreManufacturer Manufacturer { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreShoeCollection> ShoeCollections { get; set; }
        #endregion
        #endregion
    }
}
