using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreFootOption represents a foot option for a shoe. It contains properties for the foot option's name, whether it is active, the date it was created, and lists of activities and shoes associated with the foot option. It also implements the ICoreModel and ICoreMessage interfaces for consistency across core models in the application.
    /// </summary>
    public class CoreFootOption : ICoreModel, ICoreMessage
    {
        #region Private Fields
        private string _name;
        #endregion

        #region Public Properties
        public int FootOptionId { get; set; }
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

        public string Message { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        public List<CoreShoe> Shoes { get; set; }
        #endregion
        #endregion
    }
}
