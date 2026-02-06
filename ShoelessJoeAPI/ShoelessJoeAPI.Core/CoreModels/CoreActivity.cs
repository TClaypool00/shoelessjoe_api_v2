namespace ShoelessJoeAPI.Core.CoreModels
{
    public class CoreActivity
    {
        #region Public Properties
        public int ActivityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UserId { get; set; }
        public CoreUser User { get; set; }

        public int? RoleId { get; set; }
        public CoreRole Role { get; set; }

        public string Description { get; set; }

        #region Lists
        public List<CoreDescriptionItem> DescriptionItems { get; set; }
        #endregion
        #endregion
    }
}
