using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreManufacturer represents a shoe manufacturer. It contains properties for the manufacturer's name, whether it is active, the date it was created, and lists of activities and shoe models associated with the manufacturer. It also implements the ICoreModel and ICoreMessage interfaces for consistency across core models in the application.
    /// </summary>
    public class CoreManufacturer : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _manufacturerName;
        #endregion

        #region Public Properties
        public int ManufacturerId { get; set; }
        public string ManufacturerName
        {
            get
            {
                if (string.IsNullOrEmpty(_manufacturerName))
                {
                    return string.Empty;
                }

                return _manufacturerName.Trim();
            }
            set
            {
                _manufacturerName = value;
            }
        }
        public bool IsActive { get; set; }
        public DateTime DateCreated { get; set; }
        public string Message { get; set; }
        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreModel> Models { get; set; }
        #endregion
        #endregion
    }
}