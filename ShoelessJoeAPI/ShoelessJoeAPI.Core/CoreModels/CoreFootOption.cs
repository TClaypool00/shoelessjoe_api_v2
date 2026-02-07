using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreFootOption : ICoreModel
    {
        #region Public Properties
        public int FootOptionId { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreShoe> Shoes { get; set; }
        #endregion
        #endregion
    }
}
