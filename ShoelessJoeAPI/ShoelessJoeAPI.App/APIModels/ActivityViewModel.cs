namespace ShoelessJoeAPI.App.APIModels
{
    /// <summary>
    /// ActivityViewModel represents an activity.
    /// </summary>
    public class ActivityViewModel
    {
        #region Public Properties
        public int ActivityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UserId { get; set; }

        public int? RoleId { get; set; }

        public int? ShoeCollectionId { get; set; }

        public int? ShoeId { get; set; }

        public int? FootOptionId { get; set; }

        public int? ModelId { get; set; }

        public int? ManufacturerId { get; set; }

        public int? PurchaseId { get; set; }

        public int? PurchaseShoeId { get; set; }

        public int? PurchaseMessageId { get; set; }

        public int? FileId { get; set; }

        public int? UserRoleId { get; set; }

        public string Description { get; set; }

        #region Get-Only Properties
        public string CreatedAtValue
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
