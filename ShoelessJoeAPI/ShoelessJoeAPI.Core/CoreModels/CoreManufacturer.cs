namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreManufacturer
    {
        #region Public Properties
        public int ManufacturerId { get; set; }
        public string ManufacturerName { get; set; }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreModel> Models { get; set; }
        #endregion
        #endregion
    }
}