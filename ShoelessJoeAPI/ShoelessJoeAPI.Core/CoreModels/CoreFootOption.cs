namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreFootOption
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
