namespace ShoelessJoeAPI.App.APIModels
{
    public class ActivityViewModel
    {
        #region Public Properties
        public int ActivityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UserId { get; set; }
        public int? RoleId { get; set; }

        public string Description { get; set; }

        #region Get-Only Properties
        public string DateStr
        {
            get
            {
                return CreatedAt.ToShortDateString();
            }
        }
        #endregion
        #endregion
    }
}
