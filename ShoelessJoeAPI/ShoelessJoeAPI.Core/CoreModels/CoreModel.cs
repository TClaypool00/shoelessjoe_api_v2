using Microsoft.AspNetCore.Mvc.Rendering;
using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreModel represents a shoe model produced by a manufacturer. It contains properties for the model's name, whether it is active, the date it was created, and navigation properties for the manufacturer it belongs to. It also contains lists of activities and shoe collections associated with the model.
    /// </summary>
    public class CoreModel : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _name;
        #endregion

        #region Public Properties
        public int ModelId { get; set; }

        public string Name
        {
            get
            {
                if (string.IsNullOrEmpty(_name))
                {
                    return string.Empty;
                }

                return _name.Trim();
            }
            set
            {
                _name = value;
            }
        }

        public bool IsActive { get; set; }

        public DateTime DateCreated { get; set; }

        public int ManufacturerId { get; set; }
        public CoreManufacturer Manufacturer { get; set; }

        public string Message { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreShoeCollection> ShoeCollections { get; set; }
        public List<CoreManufacturer> ManufacturerDropdownItems { get; set; }
        #endregion
        #endregion
    }
}
