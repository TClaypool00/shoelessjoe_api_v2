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

        public string Description { get; set; }

        #region Lists
        public List<CoreDescriptionItem> DescriptionItems { get; set; }
        #endregion
        #endregion
    }
}
