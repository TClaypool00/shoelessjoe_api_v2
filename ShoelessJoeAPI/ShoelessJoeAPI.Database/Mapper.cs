using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.Parameters;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess
{
    /// <summary>
    /// Maps database entities to core models and vice versa.
    /// Database mapping first -> core mapping second.
    /// </summary>
    public static class Mapper
    {
        #region Activities
        public static Activity MapActivity(List<string> items, int? userId = null, int? role = null, int? footOptionId = null, int? manufacturerId = null, int? modelId = null, int? shoeId = null, int? shoeCollectionId = null, int? fileId = null, int? purchaseMessageId = null, int? purchaseId = null, int? userRoleId = null, int? purchaseShoeId = null)
        {
            var dataActivity = new Activity
            {
                UserId = userId,
                RoleId = role,
                FootOptionId = footOptionId,
                ManufacturerId = manufacturerId,
                ModelId = modelId,
                ShoeId = shoeId,
                ShoeCollectionId = shoeCollectionId,
                FileId = fileId,
                PurchaseMessageId = purchaseMessageId,
                PurchaseId = purchaseId,
                UserRoleId = userRoleId,
                PurchaseShoeId = purchaseShoeId
            };

            if (items is not null)
            {
                dataActivity.DescriptionItems = [];

                for (int i = 0; i < items.Count; i++)
                {
                    dataActivity.DescriptionItems.Add(new DescriptionItem
                    {
                        Description = items[i]
                    });
                }
            }

            return dataActivity;
        }

        public static Activity MapActivity(CoreActivity activity)
        {
            if (activity is null)
            {
                return null;
            }

            return new Activity
            {
                ActivityId = activity.ActivityId,
                CreatedAt = activity.CreatedAt,
                UserId = activity.UserId,
                ShoeId = activity.ShoeId,
                PurchaseId = activity.PurchaseId,
                RoleId = activity.RoleId,
                PurchaseShoeId = activity.PurchaseShoeId,
                FileId = activity.FileId,
                FootOptionId = activity.FootOptionId,
                ManufacturerId = activity.ManufacturerId,
                ModelId = activity.ModelId,
                PurchaseMessageId = activity.PurchaseMessageId,
                ShoeCollectionId = activity.ShoeCollectionId,
                UserRoleId = activity.UserRoleId,
                Description = activity.Description
            };
        }

        public static CoreActivity MapActivity(Activity activity)
        {
            if (activity is null)
            {
                return null;
            }
            return new CoreActivity
            {
                ActivityId = activity.ActivityId,
                CreatedAt = activity.CreatedAt,
                Description = activity.Description,
                User = activity.UserId.HasValue ? new CoreUser
                {
                    UserId = activity.UserId.Value,
                } : null,
                Role = activity.RoleId.HasValue ? new CoreRole
                {
                    RoleId = activity.RoleId.Value,
                } : null,
                Shoe = activity.ShoeId.HasValue ? new CoreShoe
                {
                    ShoeId = activity.ShoeId.Value,
                } : null,
                ShoeCollection = activity.ShoeCollectionId.HasValue ? new CoreShoeCollection
                {
                    ShoeCollectionId = activity.ShoeCollectionId.Value,
                } : null,
                Purchase = activity.PurchaseId.HasValue ? new CorePurchase
                {
                    PurchaseId = activity.PurchaseId.Value,
                } : null,
                File = activity.FileId.HasValue ? new CoreFile
                {
                    FileId = activity.FileId.Value,
                } : null,
                FootOption = activity.FootOptionId.HasValue ? new CoreFootOption
                {
                    FootOptionId = activity.FootOptionId.Value,
                } : null,
                Manufacturer = activity.ManufacturerId.HasValue ? new CoreManufacturer
                {
                    ManufacturerId = activity.ManufacturerId.Value,
                } : null,
                Model = activity.ModelId.HasValue ? new CoreModel
                {
                    ModelId = activity.ModelId.Value,
                } : null,
                PurchaseMessage = activity.PurchaseMessageId.HasValue ? new CorePurchaseMessage
                {
                    PurchaseMessageId = activity.PurchaseMessageId.Value,
                } : null,
                PurchaseShoe = activity.PurchaseShoeId.HasValue ? new CorePurchaseShoe
                {
                    PurchaseShoeId = activity.PurchaseShoeId.Value,
                } : null,
                UserRole = activity.UserRoleId.HasValue ? new CoreUserRole
                {
                    UserRoleId = activity.UserRoleId.Value,
                } : null
            };
        }

        public static CoreActivity MapActivity(string description, DateTime dateCreated)
        {
            return string.IsNullOrEmpty(description)
                ? throw new ArgumentException(null, nameof(description))
                : new CoreActivity
            {
                Description = description,
                CreatedAt = dateCreated
            };
        }
        #endregion

        #region Files
        public static DataModels.File MapFile(CoreFile file)
        {
            if (file is null)
            {
                return null;
            }
            var dataFile = new DataModels.File
            {
                FileId = file.FileId,
                FileName = file.FileName,
                DateCreated = file.DateCreated,
                IsActive = file.IsActive,
                Description = file.Description,
                FileData = file.FileData,
                IsPrimaryPhoto = file.IsPrimaryPhoto,
                PurchaseMessageId = file.PurchaseMessageId,
                ShoeCollectionId = file.ShoeCollectionId,
                ImageURL = file.ImageURL,
                ContentType = file.ContentType,
                FileSize = file.FileSize,
                Height = file.Height,
                Width = file.Width,
            };

            if (file.Activities is not null)
            {
                dataFile.Activities = [];
                for (int i = 0; i < file.Activities.Count; i++)
                {
                    dataFile.Activities.Add(MapActivity(file.Activities[i]));
                }
            }

            return dataFile;
        }

        public static CoreFile MapFile(DataModels.File file)
        {
            if (file is null)
            {
                return null;
            }
            var coreFile = new CoreFile
            {
                FileId = file.FileId,
                FileName = file.FileName,
                DateCreated = file.DateCreated,
                IsActive = file.IsActive,
                Description = file.Description,
                FileData = file.FileData,
                IsPrimaryPhoto = file.IsPrimaryPhoto,
                ImageURL = file.ImageURL,
                ContentType = file.ContentType,
                FileSize = file.FileSize,
                Height = file.Height,
                Width = file.Width,
            };

            if (file.ShoeCollection is not null)
            {
                coreFile.ShoeCollection = MapShoeCollection(file.ShoeCollection);
            }
            else if (file.ShoeCollectionId.HasValue)
            {
                coreFile.ShoeCollection = new CoreShoeCollection
                {
                    ShoeCollectionId = file.ShoeCollectionId.Value,
                };
            }

            if (file.PurchaseMessage is not null)
            {
                coreFile.PurchaseMessage = MapPurchaseMessage(file.PurchaseMessage);
            }
            else if (file.PurchaseMessageId.HasValue)
            {
                coreFile.PurchaseMessage = new CorePurchaseMessage
                {
                    PurchaseMessageId = file.PurchaseMessageId.Value,
                };
            }


            if (file.Activities is not null)
            {
                coreFile.Activities = [];
                for (int i = 0; i < file.Activities.Count; i++)
                {
                    coreFile.Activities.Add(MapActivity(file.Activities[i]));
                }
            }
            return coreFile;
        }
        #endregion

        #region Foot Options
        public static FootOption MapFootOption(CoreFootOption footOption)
        {
            if (footOption is null)
            {
                return null;
            }
            var dataFootOption = new FootOption
            {
                FootOptionId = footOption.FootOptionId,
                Name = footOption.Name,
                DateCreated = footOption.DateCreated,
                IsActive = footOption.IsActive,
            };

            if (footOption.Shoes is not null)
            {
                dataFootOption.Shoes = [];
                for (int i = 0; i < footOption.Shoes.Count; i++)
                {
                    dataFootOption.Shoes.Add(MapShoe(footOption.Shoes[i]));
                }
            }

            if (footOption.Activities is not null)
            {
                dataFootOption.Activities = [];
                for (int i = 0; i < footOption.Activities.Count; i++)
                {
                    dataFootOption.Activities.Add(MapActivity(footOption.Activities[i]));
                }
            }

            return dataFootOption;
        }

        public static CoreFootOption MapFootOption(FootOption footOption)
        {
            if (footOption is null)
            {
                return null;
            }

            var coreFootOption = new CoreFootOption
            {
                FootOptionId = footOption.FootOptionId,
                Name = footOption.Name,
                DateCreated = footOption.DateCreated,
                IsActive = footOption.IsActive
            };

            if (footOption.Activities is not null)
            {
                coreFootOption.Activities = [];
                for (int i = 0; i < footOption.Activities.Count; i++)
                {
                    coreFootOption.Activities.Add(MapActivity(footOption.Activities[i]));
                }
            }

            return coreFootOption;
        }
        #endregion

        #region Manufacturers
        public static Manufacturer MapManufacturer(CoreManufacturer manufacturer)
        {
            if (manufacturer is null)
            {
                return null;
            }

            var dataManufacturer = new Manufacturer
            {
                ManufacturerId = manufacturer.ManufacturerId,
                ManufacturerName = manufacturer.ManufacturerName,
                DateCreated = manufacturer.DateCreated,
                IsActive = manufacturer.IsActive,
            };

            if (manufacturer.Models is not null)
            {
                dataManufacturer.Models = [];
                for (int i = 0; i < manufacturer.Models.Count; i++)
                {
                    dataManufacturer.Models.Add(MapModel(manufacturer.Models[i]));
                }
            }

            if (manufacturer.Activities is not null)
            {
                dataManufacturer.Activities = [];
                for (int i = 0; i < manufacturer.Activities.Count; i++)
                {
                    dataManufacturer.Activities.Add(MapActivity(manufacturer.Activities[i]));
                }
            }

            return dataManufacturer;
        }

        public static CoreManufacturer MapManufacturer(Manufacturer manufacturer)
        {
            if (manufacturer is null)
            {
                return null;
            }

            var coreManufacturer = new CoreManufacturer
            {
                ManufacturerId = manufacturer.ManufacturerId,
                ManufacturerName = manufacturer.ManufacturerName,
                DateCreated = manufacturer.DateCreated,
                IsActive = manufacturer.IsActive,
            };

            if (manufacturer.Models is not null)
            {
                coreManufacturer.Models = [];
                for (int i = 0; i < manufacturer.Models.Count; i++)
                {
                    coreManufacturer.Models.Add(MapModel(manufacturer.Models[i]));
                }
            }

            if (manufacturer.Activities is not null)
            {
                coreManufacturer.Activities = [];
                for (int i = 0; i < manufacturer.Activities.Count; i++)
                {
                    coreManufacturer.Activities.Add(MapActivity(manufacturer.Activities[i]));
                }
            }

            return coreManufacturer;
        }
        #endregion

        #region Models
        public static Model MapModel(CoreModel model)
        {
            if (model is null)
            {
                return null;
            }

            var dataModel = new Model
            {
                ModelId = model.ModelId,
                Name = model.Name,
                DateCreated = model.DateCreated,
                IsActive = model.IsActive,
                ManufacturerId = model.Manufacturer.ManufacturerId,
            };

            if (model.Activities is not null)
            {
                dataModel.Activities = [];

                for(int i = 0; i < model.Activities.Count; i++)
                {
                    dataModel.Activities.Add(MapActivity(model.Activities[i]));
                }
            }

            return dataModel;
        }

        public static CoreModel MapModel(Model model)
        {
            if (model is null)
            {
                return null;
            }

            var coreModel = new CoreModel
            {
                ModelId = model.ModelId,
                Name = model.Name,
                DateCreated = model.DateCreated,
                IsActive = model.IsActive,
                ManufacturerId = model.ManufacturerId,
                Manufacturer = MapManufacturer(model.Manufacturer)
            };

            if (model.Activities is not null)
            {
                coreModel.Activities = [];

                for (int i = 0; i < model.Activities.Count; i++)
                {
                    coreModel.Activities.Add(MapActivity(model.Activities[i]));
                }
            }

            if (model.ShoeCollections is not null)
            {
                coreModel.ShoeCollections = [];

                for (int i = 0; i < model.ShoeCollections.Count; i++)
                {
                    coreModel.ShoeCollections.Add(MapShoeCollection(model.ShoeCollections[i]));
                }
            }

            if (model.ManufacturerDropDownItems is not null)
            {
                coreModel.ManufacturerDropdownItems = [];

                for (int i = 0; i < model.ManufacturerDropDownItems.Count; i++)
                {
                    coreModel.ManufacturerDropdownItems.Add(MapManufacturer(model.ManufacturerDropDownItems[i]));
                }
            }

            return coreModel;
        }
        #endregion

        #region Purchases
        public static Purchase MapPurchase(CorePurchase purchase)
        {
            if (purchase is null)
            {
                return null;
            }
            var dataPurchase = new Purchase
            {
                PurchaseId = purchase.PurchaseId,
                DateCreated = purchase.DateCreated,
                IsActive = purchase.IsActive,
                DatePurchased = purchase.DatePurchased,
                BuyerId = purchase.Buyer.UserId,
                NicName = purchase.NickName,
                SellerId = purchase.Seller.UserId,
            };

            if (purchase.Activities is not null)
            {
                dataPurchase.Activities = [];
                for (int i = 0; i < purchase.Activities.Count; i++)
                {
                    dataPurchase.Activities.Add(MapActivity(purchase.Activities[i]));
                }
            }

            if (purchase.PurchaseMessages is not null)
            {
                dataPurchase.PurchaseMessages = [];
                for (int i = 0; i < purchase.PurchaseMessages.Count; i++)
                {
                    dataPurchase.PurchaseMessages.Add(MapPurchaseMessage(purchase.PurchaseMessages[i]));
                }
            }

            if (purchase.PurchaseShoes is not null)
            {
                dataPurchase.PurchaseShoes = [];
                for (int i = 0; i < purchase.PurchaseShoes.Count; i++)
                {
                    dataPurchase.PurchaseShoes.Add(MapPurchaseShoe(purchase.PurchaseShoes[i]));
                }
            }

            return dataPurchase;
        }

        public static CorePurchase MapPurchase(Purchase purchase)
        {
            if (purchase is null)
            {
                return null;
            }
            var corePurchase = new CorePurchase
            {
                PurchaseId = purchase.PurchaseId,
                DateCreated = purchase.DateCreated,
                IsActive = purchase.IsActive,
                DatePurchased = purchase.DatePurchased,
                BuyerId = purchase.BuyerId,
                Buyer = MapUser(purchase.Buyer),
                Seller = MapUser(purchase.Seller),
                NickName = purchase.NicName,
                IsSeller = purchase.IsSeller,
            };
            if (purchase.Activities is not null)
            {
                corePurchase.Activities = [];
                for (int i = 0; i < purchase.Activities.Count; i++)
                {
                    corePurchase.Activities.Add(MapActivity(purchase.Activities[i]));
                }
            }
            if (purchase.PurchaseMessages is not null)
            {
                corePurchase.PurchaseMessages = [];
                for (int i = 0; i < purchase.PurchaseMessages.Count; i++)
                {
                    corePurchase.PurchaseMessages.Add(MapPurchaseMessage(purchase.PurchaseMessages[i]));
                }
            }
            if (purchase.PurchaseShoes is not null)
            {
                corePurchase.PurchaseShoes = [];
                for (int i = 0; i < purchase.PurchaseShoes.Count; i++)
                {
                    corePurchase.PurchaseShoes.Add(MapPurchaseShoe(purchase.PurchaseShoes[i]));
                }
            }

            if (purchase.Files is not null)
            {
                corePurchase.Files = [];

                for (int i = 0; i < purchase.Files.Count; i++)
                {
                    corePurchase.Files.Add(MapFile(purchase.Files[i]));
                }
            }

            return corePurchase;
        }
        #endregion

        #region Purchase Messages
        public static PurchaseMessage MapPurchaseMessage(CorePurchaseMessage purchaseMessage)
        {
            if (purchaseMessage is null)
            {
                return null;
            }
            var dataPurchaseMessage = new PurchaseMessage
            {
                PurchaseMessageId = purchaseMessage.PurchaseMessageId,
                Message = purchaseMessage.Text,
                DateCreated = purchaseMessage.DateCreated,
                IsActive = purchaseMessage.IsActive,
                SenderId = purchaseMessage.Sender.UserId,
                PurchaseId = purchaseMessage.Purchase.PurchaseId,
            };

            if (purchaseMessage.Activities is not null)
            {
                dataPurchaseMessage.Activities = [];
                for (int i = 0; i < purchaseMessage.Activities.Count; i++)
                {
                    dataPurchaseMessage.Activities.Add(MapActivity(purchaseMessage.Activities[i]));
                }
            }

            if (purchaseMessage.Files is not null)
            {
                dataPurchaseMessage.Files = [];
                for (int i = 0; i < purchaseMessage.Files.Count; i++)
                {
                    dataPurchaseMessage.Files.Add(MapFile(purchaseMessage.Files[i]));
                }
            }

            return dataPurchaseMessage;
        }

        public static CorePurchaseMessage MapPurchaseMessage(PurchaseMessage purchaseMessage)
        {
            if (purchaseMessage is null)
            {
                return null;
            }
            var corePurchaseMessage = new CorePurchaseMessage
            {
                PurchaseMessageId = purchaseMessage.PurchaseMessageId,
                Text = purchaseMessage.Message,
                DateCreated = purchaseMessage.DateCreated,
                IsActive = purchaseMessage.IsActive,
                Sender = MapUser(purchaseMessage.Sender),
                Purchase = MapPurchase(purchaseMessage.Purchase)
            };
            if (purchaseMessage.Activities is not null)
            {
                corePurchaseMessage.Activities = [];
                for (int i = 0; i < purchaseMessage.Activities.Count; i++)
                {
                    corePurchaseMessage.Activities.Add(MapActivity(purchaseMessage.Activities[i]));
                }
            }
            if (purchaseMessage.Files is not null)
            {
                corePurchaseMessage.Files = [];
                for (int i = 0; i < purchaseMessage.Files.Count; i++)
                {
                    corePurchaseMessage.Files.Add(MapFile(purchaseMessage.Files[i]));
                }
            }
            return corePurchaseMessage;
        }
        #endregion

        #region Purchase Shoes
        public static PurchaseShoe MapPurchaseShoe(CorePurchaseShoe purchaseShoe)
        {
            if (purchaseShoe is null)
            {
                return null;
            }
            var dataPurchaseShoe = new PurchaseShoe
            {
                PurchaseShoeId = purchaseShoe.PurchaseShoeId,
                PurchaseId = purchaseShoe.PurchaseId,
                ShoeId = purchaseShoe.Shoe.ShoeId,
                DateCreated = purchaseShoe.DateCreated,
                IsActive = purchaseShoe.IsActive
            };

            if (purchaseShoe.Activities is not null)
            {
                dataPurchaseShoe.Activities = [];
                for (int i = 0; i < purchaseShoe.Activities.Count; i++)
                {
                    dataPurchaseShoe.Activities.Add(MapActivity(purchaseShoe.Activities[i]));
                }
            }

            return dataPurchaseShoe;
        }

        public static CorePurchaseShoe MapPurchaseShoe(PurchaseShoe purchaseShoe)
        {
            if (purchaseShoe is null)
            {
                return null;
            }
            var corePurchaseShoe = new CorePurchaseShoe
            {
                PurchaseShoeId = purchaseShoe.PurchaseShoeId,
                PurchaseId = purchaseShoe.PurchaseId,
                Purchase = MapPurchase(purchaseShoe.Purchase),
                ShoeId = purchaseShoe.ShoeId,
                Shoe = MapShoe(purchaseShoe.Shoe),
                DateCreated = purchaseShoe.DateCreated,
                IsActive = purchaseShoe.IsActive,
                InPurchase = purchaseShoe.InPurchase,
                NickName = purchaseShoe.NicName
            };

            if (purchaseShoe.Activities is not null)
            {
                corePurchaseShoe.Activities = [];
                for (int i = 0; i < purchaseShoe.Activities.Count; i++)
                {
                    corePurchaseShoe.Activities.Add(MapActivity(purchaseShoe.Activities[i]));
                }
            }
            return corePurchaseShoe;
        }
        #endregion

        #region Roles
        public static Role MapRole(CoreRole role)
        {
            if (role is null)
            {
                return null;
            }

            var dataRole = new Role
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected,
                IsActive = role.IsActive,
                DateCreated = role.DateCreated
            };

            if (role.UserRoles is not null)
            {
                dataRole.UserRoles = [];
                for (int i = 0; i < role.UserRoles.Count; i++)
                {
                    dataRole.UserRoles.Add(MapUserRole(role.UserRoles[i]));
                }
            }

            if (role.Activities is not null)
            {
                dataRole.Activities = [];
                for (int i = 0; i < role.Activities.Count; i++)
                {
                    dataRole.Activities.Add(MapActivity(role.Activities[i]));
                }
            }

            return dataRole;
        }

        public static CoreRole MapRole(Role role)
        {
            if (role is null)
            {
                return null;
            }

            var coreRole = new CoreRole
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected,
                IsActive = role.IsActive,
                DateCreated = role.DateCreated,
            };

            if (role.UserRoles is not null)
            {
                coreRole.UserRoles = [];
                for (int i = 0; i < role.UserRoles.Count; i++)
                {
                    coreRole.UserRoles.Add(MapUserRole(role.UserRoles[i]));
                }
            }

            if (role.Activities is not null)
            {
                coreRole.Activities = [];
                for (int i = 0; i < role.Activities.Count; i++)
                {
                    coreRole.Activities.Add(MapActivity(role.Activities[i]));
                }
            }

            return coreRole;
        }
        #endregion

        #region Shoes
        public static Shoe MapShoe(CoreShoe shoe)
        {
            if (shoe is null)
            {
                return null;
            }

            var dataShoe = new Shoe
            {
                ShoeId = shoe.ShoeId,
                Size = shoe.Size,
                DateCreated = shoe.DateCreated,
                IsActive = shoe.IsActive,
                FootOptionId = shoe.FootOption.FootOptionId,
                ShoeCollectionId = shoe.ShoeCollection.ShoeCollectionId,
                NickName = shoe.NickName,
            };

            if (shoe.Activities is not null)
            {
                dataShoe.Activities = [];

                for (int i = 0; shoe.Activities.Count > 0; i++)
                {
                    dataShoe.Activities.Add(MapActivity(shoe.Activities[i]));
                }
            }

            if (shoe.PurchaseShoes is not null)
            {
                dataShoe.PurchaseShoes = [];
                for (int i = 0; shoe.PurchaseShoes.Count > 0; i++)
                {
                    dataShoe.PurchaseShoes.Add(MapPurchaseShoe(shoe.PurchaseShoes[i]));
                }
            }

            return dataShoe;
        }

        public static CoreShoe MapShoe(Shoe shoe)
        {
            if (shoe is null)
            {
                return null;
            }

            var coreShoe = new CoreShoe
            {
                ShoeId = shoe.ShoeId,
                Size = shoe.Size,
                DateCreated = shoe.DateCreated,
                NickName = shoe.NickName,
                IsActive = shoe.IsActive,
                FootOption = MapFootOption(shoe.FootOption),
                ShoeCollection = MapShoeCollection(shoe.ShoeCollection),
                ShoeCollectionDropDown = shoe.ShoeCollectionDropDown,
                FootOptionDropDown = shoe.ShoeCollectionDropDown,
            };

            if (shoe.FootOption is not null)
            {
                coreShoe.FootOption = MapFootOption(shoe.FootOption);
            }
            else
            {
                coreShoe.FootOption = new CoreFootOption
                {
                    FootOptionId = shoe.FootOptionId,
                };
            }

            if (shoe.ShoeCollection is not null)
            {
                coreShoe.ShoeCollection = MapShoeCollection(shoe.ShoeCollection);
            }
            else
            {
                coreShoe.ShoeCollection = new CoreShoeCollection
                {
                    ShoeCollectionId = shoe.ShoeCollectionId
                };
            }

            if (shoe.Activities is not null)
            {
                coreShoe.Activities = [];

                for (int i = 0; i < shoe.Activities.Count; i++)
                {
                    coreShoe.Activities.Add(MapActivity(shoe.Activities[i]));
                }
            }

            if (shoe.PurchaseShoes is not null)
            {
                coreShoe.PurchaseShoes = [];
                for (int i = 0; i < shoe.PurchaseShoes.Count; i++)
                {
                    coreShoe.PurchaseShoes.Add(MapPurchaseShoe(shoe.PurchaseShoes[i]));
                }
            }

            return coreShoe;
        }
        #endregion

        #region Shoe Collections
        public static ShoeCollection MapShoeCollection(CoreShoeCollection shoeCollection)
        {
            if (shoeCollection is null)
            {
                return null;
            }

            var dataShoeCollection = new ShoeCollection
            {
                ShoeCollectionId = shoeCollection.ShoeCollectionId,
                DateCreated = shoeCollection.DateCreated,
                IsActive = shoeCollection.IsActive,
                ModelId = shoeCollection.Model.ModelId,
                UserId = shoeCollection.User.UserId,
                NickName = shoeCollection.NickName,
                IsEditable = shoeCollection.IsEditable,
            };

            if (shoeCollection.Activities is not null)
            {
                dataShoeCollection.Activities = [];

                for(int i = 0; i < shoeCollection.Activities.Count; i++)
                {
                    dataShoeCollection.Activities.Add(MapActivity(shoeCollection.Activities[i]));
                }
            }

            if (shoeCollection.Shoes is not null)
            {
                dataShoeCollection.Shoes = [];

                for (int i = 0; i < shoeCollection.Shoes.Count; i++)
                {
                    dataShoeCollection.Shoes.Add(MapShoe(shoeCollection.Shoes[i]));
                }
            }

            if (shoeCollection.Files is not null)
            {
                dataShoeCollection.Files = [];
                for (int i = 0; i < shoeCollection.Files.Count; i++)
                {
                    dataShoeCollection.Files.Add(MapFile(shoeCollection.Files[i]));
                }
            }

            return dataShoeCollection;
        }

        public static CoreShoeCollection MapShoeCollection(ShoeCollection shoeCollection)
        {
            if (shoeCollection is null)
            {
                return null;
            }

            var coreShoeCollection = new CoreShoeCollection
            {
                ShoeCollectionId = shoeCollection.ShoeCollectionId,
                DateCreated = shoeCollection.DateCreated,
                NickName = shoeCollection.NickName,
                IsActive = shoeCollection.IsActive,
                Model = MapModel(shoeCollection.Model),
                User = MapUser(shoeCollection.User),
                ModelDropDownList = shoeCollection.ModelDropDownList,
                IsEditable = shoeCollection.IsEditable,
                PurchaseId = shoeCollection.PurchaseId
            };

            if (shoeCollection.Activities is not null)
            {
                coreShoeCollection.Activities = [];

                for (int i = 0; i < shoeCollection.Activities.Count; i++)
                {
                    coreShoeCollection.Activities.Add(MapActivity(shoeCollection.Activities[i]));
                }
            }

            if (shoeCollection.Shoes is not null)
            {
                coreShoeCollection.Shoes = [];

                for (int i = 0; i < shoeCollection.Shoes.Count; i++)
                {
                    coreShoeCollection.Shoes.Add(MapShoe(shoeCollection.Shoes[i]));
                }
            }

            if (shoeCollection.PrimaryPicture is not null)
            {
                coreShoeCollection.PrimaryPicture = MapFile(shoeCollection.PrimaryPicture);
            }

            if (shoeCollection.Files is not null)
            {
                coreShoeCollection.Files = [];
                for (int i = 0; i < shoeCollection.Files.Count; i++)
                {
                    coreShoeCollection.Files.Add(MapFile(shoeCollection.Files[i]));
                }
            }

            if (shoeCollection.ManufacturerDropDownList is not null)
            {
                coreShoeCollection.ManufacturerDropDownList = [];
                for (int i = 0; i < shoeCollection.ManufacturerDropDownList.Count; i++)
                {
                    coreShoeCollection.ManufacturerDropDownList.Add(MapManufacturer(shoeCollection.ManufacturerDropDownList[i]));
                }
            }

            return coreShoeCollection;
        }
        #endregion

        #region User Roles
        public static UserRole MapUserRole(CoreUserRole userRole)
        {
            if (userRole is null)
            {
                return null;
            }

            return new UserRole
            {
                UserRoleId = userRole.UserRoleId,
                UserId = userRole.User.UserId,
                RoleId = userRole.Role.RoleId,
                DateCreated = userRole.DateCreated,
                IsActive = userRole.IsActive
            };
        }

        public static CoreUserRole MapUserRole(UserRole userRole)
        {
            if (userRole is null)
            {
                return null;
            }
            return new CoreUserRole
            {
                UserRoleId = userRole.UserRoleId,
                UserId = userRole.UserId,
                User = MapUser(userRole.User),
                RoleId = userRole.RoleId,
                Role = MapRole(userRole.Role),
                DateCreated = userRole.DateCreated,
                IsActive = userRole.IsActive
            };
        }
        #endregion

        #region Users
        public static User MapUser(CoreUser user)
        {
            if (user is null)
            {
                return null;
            }

            var dataUser = new User
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
                PhoneNumber = user.PhoneNumber,
                DateCreated = user.DateCreated,
                IsActive = user.IsActive,
            };

            if (user.Activities is not null)
            {
                dataUser.Activities = [];
                for (int i = 0; i < user.Activities.Count; i++)
                {
                    dataUser.Activities.Add(MapActivity(user.Activities[i]));
                }
            }

            if (user.Purchases is not null)
            {
                dataUser.Purchases = [];
                for (int i = 0; i < user.Purchases.Count; i++)
                {
                    dataUser.Purchases.Add(MapPurchase(user.Purchases[i]));
                }
            }

            if (user.PurchaseMessages is not null)
            {
                dataUser.PurchaseMessages = [];
                for (int i = 0; i < user.PurchaseMessages.Count; i++)
                {
                    dataUser.PurchaseMessages.Add(MapPurchaseMessage(user.PurchaseMessages[i]));
                }
            }

            if (user.Roles is not null)
            {
                dataUser.Roles = [];

                for (int i = 0; i < user.Roles.Count; i++)
                {
                    dataUser.Roles.Add(MapRole(user.Roles[i]));
                }
            }

            if (user.ShoeCollections is not null)
            {
                dataUser.ShoeCollections = [];
                for (int i = 0; i < user.ShoeCollections.Count; i++)
                {
                    dataUser.ShoeCollections.Add(MapShoeCollection(user.ShoeCollections[i]));
                }
            }

            if (user.UserRoles is not null)
            {
                dataUser.UserRoles = [];
                for (int i = 0; i < user.UserRoles.Count; i++)
                {
                    dataUser.UserRoles.Add(MapUserRole(user.UserRoles[i]));
                }
            }


            return dataUser;
        }

        public static CoreUser MapUser(User user)
        {
            if (user is null)
            {
                return null;
            }

            var coreUser = new CoreUser
            {
                UserId = user.UserId,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                Password = user.Password,
                PhoneNumber = user.PhoneNumber,
                DateCreated = user.DateCreated,
                IsActive = user.IsActive,
            };

            if (user.Activities is not null)
            {
                coreUser.Activities = [];
                for (int i = 0; i < user.Activities.Count; i++)
                {
                    coreUser.Activities.Add(MapActivity(user.Activities[i]));
                }
            }

            if (user.Purchases is not null)
            {
                coreUser.Purchases = [];
                for (int i = 0; i < user.Purchases.Count; i++)
                {
                    coreUser.Purchases.Add(MapPurchase(user.Purchases[i]));
                }
            }

            if (user.PurchaseMessages is not null)
            {
                coreUser.PurchaseMessages = [];
                for (int i = 0; i < user.PurchaseMessages.Count; i++)
                {
                    coreUser.PurchaseMessages.Add(MapPurchaseMessage(user.PurchaseMessages[i]));
                }
            }

            if (user.Roles is not null)
            {
                coreUser.Roles = [];

                for (int i = 0; i < user.Roles.Count; i++)
                {
                    coreUser.Roles.Add(MapRole(user.Roles[i]));
                }
            }

            if (user.ShoeCollections is not null)
            {
                coreUser.ShoeCollections = [];
                for (int i = 0; i < user.ShoeCollections.Count; i++)
                {
                    coreUser.ShoeCollections.Add(MapShoeCollection(user.ShoeCollections[i]));
                }
            }

            if (user.UserRoles is not null)
            {
                coreUser.UserRoles = [];
                for (int i = 0; i < user.UserRoles.Count; i++)
                {
                    coreUser.UserRoles.Add(MapUserRole(user.UserRoles[i]));
                }
            }

            return coreUser;
        }
        #endregion
    }
}
