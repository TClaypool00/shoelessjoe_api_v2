namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreActivity represents an activity that occurs within the application. It contains properties for the activity ID, creation date, and navigation properties for the user, role, shoe collection, shoe, foot option, model, manufacturer, purchase, purchase shoe, and purchase message associated with the activity. It also contains a description of the activity and a list of description items that provide additional details about the activity.
    /// </summary>
    public class CoreActivity
    {
        #region Public Properties
        public int ActivityId { get; set; }
        public DateTime CreatedAt { get; set; }
        public int? UserId { get; set; }
        public CoreUser User { get; set; }

        public int? RoleId { get; set; }
        public CoreRole Role { get; set; }

        public int? ShoeCollectionId { get; set; }
        public CoreShoeCollection ShoeCollection { get; set; }

        public int? ShoeId { get; set; }
        public CoreShoe Shoe { get; set; }

        public int? FootOptionId { get; set; }
        public CoreFootOption FootOption { get; set; }

        public int? ModelId { get; set; }
        public CoreModel Model { get; set; }

        public int? ManufacturerId { get; set; }
        public CoreManufacturer Manufacturer { get; set; }

        public int? PurchaseId { get; set; }
        public CorePurchase Purchase { get; set; }

        public int? PurchaseShoeId { get; set; }
        public CorePurchaseShoe PurchaseShoe { get; set; }

        public int? PurchaseMessageId { get; set; }
        public CorePurchaseMessage PurchaseMessage { get; set; }

        public int? FileId { get; set; }
        public CoreFile File { get; set; }

        public int? UserRoleId { get; set; }
        public CoreUserRole UserRole { get; set; }

        public string Description { get; set; }

        #region Lists
        public List<CoreDescriptionItem> DescriptionItems { get; set; }
        #endregion
        #endregion
    }
}
