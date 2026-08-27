using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.APIModels.PostModels;
using ShoelessJoeAPI.App.App_Code.Extensions;
using ShoelessJoeAPI.Core.CoreModels;

namespace ShoelessJoeAPI.App.App_Code
{
    public static class APIMapper
    {
        #region Public Methods
        #region Activity
        public static ActivityViewModel MapActivity(CoreActivity coreActivity)
        {
            return new ActivityViewModel
            {
                ActivityId = coreActivity.ActivityId,
                CreatedAt = coreActivity.CreatedAt,
                UserId = coreActivity?.User.UserId,
                RoleId = coreActivity?.Role.RoleId,
                ManufacturerId = coreActivity?.Manufacturer.ManufacturerId,
                FileId = coreActivity?.File.FileId,
                FootOptionId = coreActivity?.FootOption.FootOptionId,
                ModelId = coreActivity?.Model.ModelId,
                PurchaseId = coreActivity?.Purchase.PurchaseId,
                PurchaseMessageId = coreActivity?.PurchaseMessage.PurchaseMessageId,
                PurchaseShoeId = coreActivity?.PurchaseShoe.PurchaseShoeId,
                ShoeCollectionId = coreActivity?.ShoeCollection.ShoeCollectionId,
                ShoeId = coreActivity?.Shoe.ShoeId,
                UserRoleId = coreActivity.UserRole.UserRoleId,
                Description = coreActivity.Description
            };
        }
        #endregion

        #region Files
        public static async Task<CoreFile> MapFile(FileViewModel file)
        {
            var coreFile = new CoreFile
            {
                FileId = file.FileId,
                DateCreated = file.DateCreated,
                Description = file.Description,
                IsActive = file.IsActive,
                IsPrimaryPhoto = file.IsPrimaryPhoto,
                ImageURL = file.ImageURL,
                Width = file.Width,
                Height = file.Height,
            };

            if (file.ShoeCollectionId.HasValue)
            {
                coreFile.ShoeCollection = new CoreShoeCollection
                {
                    ShoeCollectionId = file.ShoeCollectionId.Value,
                };
            }

            if (file.PurchaseMessageId.HasValue)
            {
                coreFile.PurchaseMessage = new CorePurchaseMessage
                {
                    PurchaseMessageId = file.PurchaseMessageId.Value,
                };
            }

            if (file.File is not null)
            {
                coreFile.ContentType = file.File.ContentType;
                coreFile.FileName = file.File.FileName;
                coreFile.FileData = await file.File.GetByteArray();
                coreFile.FileSize = file.File.Length;
            }
            else
            {
                coreFile.ContentType = string.Empty;
                coreFile.FileName = string.Empty;
                coreFile.FileData = null;
                coreFile.FileSize = 0;
            }

            return coreFile;
        }

        public static FileViewModel MapFile(CoreFile file)
        {
            return new FileViewModel
            {
                FileId = file.FileId,
                DateCreated = file.DateCreated,
                Description = file.Description,
                IsActive = file.IsActive,
                IsPrimaryPhoto = file.IsPrimaryPhoto,
                ImageURL = file.ImageURL,
                ContentType = file.ContentType,
                FileSize = file.FileSize,
                Height = file.Height,
                Width = file.Width,
                ShoeCollectionId = file.ShoeCollection?.ShoeCollectionId,
                PurchaseMessageId = file.PurchaseMessage?.PurchaseMessageId,
                //TODO: Figure out logic for file
            };
        }
        #endregion

        #region Foot Options
        public static CoreFootOption MapFootOption(FootOptionViewModel model)
        {
            return new CoreFootOption
            {
                FootOptionId = model.FootOptionId,
                Name = model.Name,
                DateCreated = model.DateCreated,
                IsActive = model.IsActive,
                Message = model.Message,
            };
        }

        public static FootOptionViewModel MapFootOption(CoreFootOption model)
        {
            return new FootOptionViewModel
            {
                FootOptionId = model.FootOptionId,
                Name = model.Name,
                DateCreated = model.DateCreated,
                IsActive = model.IsActive,
                Message = model.Message,
            };
        }
        #endregion

        #region Manufacturers
        public static CoreManufacturer MapManufacturer(ManufacturerViewModel model)
        {
            return new CoreManufacturer
            {
                ManufacturerId = model.ManufacturerId,
                ManufacturerName = model.ManufacturerName,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
            };
        }

        public static ManufacturerViewModel MapManufacturer(CoreManufacturer model)
        {
            return new ManufacturerViewModel
            {
                ManufacturerId = model.ManufacturerId,
                ManufacturerName = model.ManufacturerName,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
            };
        }
        #endregion

        #region Models
        public static CoreModel MapModel(ModelViewModel model)
        {
            var coreModel = new CoreModel
            {
                ModelId = model.ModelId,
                Name = model.Name,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
                Manufacturer = new CoreManufacturer
                {
                    ManufacturerId = model.ManufacturerId,
                },
            };

            if (model.ManufacturerDropdownItems != null)
            {
                coreModel.ManufacturerDropdownItems = [];

                for (int i = 0; i < model.ManufacturerDropdownItems.Count; i++)
                {
                    coreModel.ManufacturerDropdownItems.Add(MapManufacturer(model.ManufacturerDropdownItems[i]));
                }
            }

            return coreModel;
        }

        public static ModelViewModel MapModel(CoreModel model)
        {
            var modelViewModel = new ModelViewModel
            {
                ModelId = model.ModelId,
                Name = model.Name,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
                ManufacturerId = model.Manufacturer.ManufacturerId,
                ManufacturerName = model.Manufacturer.ManufacturerName
            };

            if (model.ManufacturerDropdownItems != null)
            {
                modelViewModel.ManufacturerDropdownItems = [];

                for (int i = 0; i < model.ManufacturerDropdownItems.Count; i++)
                {
                    modelViewModel.ManufacturerDropdownItems.Add(MapManufacturer(model.ManufacturerDropdownItems[i]));
                }
            }

            return modelViewModel;
        }
        #endregion

        #region Purchases
        public static async Task<CorePurchase> MapPurchase(PurchaseViewModel purchase)
        {
            var corePurchase = new CorePurchase
            {
                PurchaseId = purchase.PurchaseId,
                NickName = purchase.NickName,
                DateCreated = purchase.DateCreated,
                DatePurchased = purchase.DatePurchased,
                IsActive = purchase.IsActive,
                Message = purchase.Message,
                Buyer = new CoreUser
                {
                    UserId = purchase.BuyerId,
                },
                Seller = new CoreUser
                {
                    UserId = purchase.SellerId,
                }
            };

            if (purchase.PurchaseShoes != null)
            {
                corePurchase.PurchaseShoes = [];

                for (int i = 0; i < purchase.PurchaseShoes.Count; i++)
                {
                    corePurchase.PurchaseShoes.Add(MapPurchaseShoe(purchase.PurchaseShoes[i]));
                }
            }

            if (purchase.PurchaseMessages != null)
            {
                corePurchase.PurchaseMessages = [];

                for (int i = 0; i < purchase.PurchaseMessages.Count; i++)
                {
                    corePurchase.PurchaseMessages.Add(await MapPurchaseMessage(purchase.PurchaseMessages[i]));
                }
            }

            return corePurchase;
        }

        public static PurchaseViewModel MapPurchase(CorePurchase purchase)
        {
            var purchaseViewModel = new PurchaseViewModel
            {
                PurchaseId = purchase.PurchaseId,
                NickName = purchase.NickName,
                DateCreated = purchase.DateCreated,
                DatePurchased = purchase.DatePurchased,
                IsActive = purchase.IsActive,
                Message = purchase.Message,
                BuyerId = purchase.Buyer.UserId,
                BuyerDisplayName = purchase.Buyer.DisplayName,
                SellerId = purchase.Seller.UserId,
                SellerDisplayName = purchase.Seller.DisplayName,
                IsSeller = purchase.IsSeller,
            };

            if (purchase.PurchaseMessages != null)
            {
                purchaseViewModel.PurchaseMessages = [];

                for (int i = 0; i < purchase.PurchaseMessages.Count; i++)
                {
                    purchaseViewModel.PurchaseMessages.Add(MapPurchaseMessage(purchase.PurchaseMessages[i]));
                }
            }

            if (purchase.PurchaseShoes != null)
            {
                purchaseViewModel.PurchaseShoes = [];

                for (int i = 0; i < purchase.PurchaseShoes.Count; i++)
                {
                    purchaseViewModel.PurchaseShoes.Add(MapPurchaseShoe(purchase.PurchaseShoes[i]));
                }
            }

            if (purchase.Files != null)
            {
                purchaseViewModel.Files = [];

                for (int i = 0; i < purchase.Files.Count; i++)
                {
                    purchaseViewModel.Files.Add(MapFile(purchase.Files[i]));
                }
            }

            return purchaseViewModel;
        }
        #endregion

        #region Purchase Messages
        public static async Task<CorePurchaseMessage> MapPurchaseMessage(PurchaseMessageViewModel purchaseMessage)
        {
            var corePurchaseMessage = new CorePurchaseMessage
            {
                PurchaseMessageId = purchaseMessage.PurchaseMessageId,
                Text = purchaseMessage.Text,
                IsActive = purchaseMessage.IsActive,
                Message = purchaseMessage.Message,
                DateCreated = purchaseMessage.DateCreated,
                Purchase = new CorePurchase
                {
                    PurchaseId = purchaseMessage.PurchaseId,
                },
                Sender = new CoreUser
                {
                    UserId = purchaseMessage.SenderId,
                }
            };

            if (purchaseMessage.Files is not null)
            {
                corePurchaseMessage.Files = [];

                for (int i = 0; i < purchaseMessage.Files.Count; i++)
                {
                    corePurchaseMessage.Files.Add(await MapFile(purchaseMessage.Files[i]));
                }
            }

            return corePurchaseMessage;
        }

        public static PurchaseMessageViewModel MapPurchaseMessage(CorePurchaseMessage purchaseMessage)
        {
            var purchaseMessageViewModel = new PurchaseMessageViewModel
            {
                PurchaseMessageId = purchaseMessage.PurchaseMessageId,
                Text = purchaseMessage.Text,
                IsActive = purchaseMessage.IsActive,
                Message = purchaseMessage.Message,
                DateCreated = purchaseMessage.DateCreated,
                SenderId = purchaseMessage.Sender.UserId,
                SenderDisplayName = purchaseMessage.Sender.DisplayName,
                PurchaseId = purchaseMessage.Purchase.PurchaseId,
            };

            if (purchaseMessage.Files is not null)
            {
                purchaseMessageViewModel.Files = [];

                for (int i = 0; i < purchaseMessage.Files.Count; i++)
                {
                    purchaseMessageViewModel.Files.Add(MapFile(purchaseMessage.Files[i]));
                }
            }

            return purchaseMessageViewModel;
        }
        #endregion

        #region Purchase Shoes
        public static CorePurchaseShoe MapPurchaseShoe(PurchaseShoeViewModel purchaseShoe)
        {
            return new CorePurchaseShoe
            {
                PurchaseShoeId = purchaseShoe.PurchaseShoeId,
                NickName = purchaseShoe.NickName,
                DateCreated = purchaseShoe.DateCreated,
                IsActive = purchaseShoe.IsActive,
                InPurchase = purchaseShoe.InPurchase,
                Message = purchaseShoe.Message,
                    PurchaseId = purchaseShoe.PurchaseId,
                Shoe = new CoreShoe
                {
                    ShoeId = purchaseShoe.ShoeId,
                }
            };
        }

        public static PurchaseShoeViewModel MapPurchaseShoe(CorePurchaseShoe purchaseShoe)
        {
            return new PurchaseShoeViewModel
            {
                PurchaseShoeId = purchaseShoe.PurchaseShoeId,
                NickName = purchaseShoe.NickName,
                DateCreated = purchaseShoe.DateCreated,
                IsActive = purchaseShoe.IsActive,
                InPurchase = purchaseShoe.InPurchase,
                Message = purchaseShoe.Message,
                PurchaseId = purchaseShoe.Purchase.PurchaseId,
                ShoeId = purchaseShoe.Shoe.ShoeId
            };
        }
        #endregion

        #region Roles
        public static CoreRole MapRole(RoleViewModel model)
        {
            return new CoreRole
            {
                RoleId = model.RoleId,
                RoleName = model.RoleName,
                Selected = model.Selected,
                IsActive = model.IsActive,
                DateCreated = model.DateCreated,
                Message = model.Message,
            };
        }

        public static RoleViewModel MapRole(CoreRole coreRole)
        {
            return new RoleViewModel
            {
                RoleId = coreRole.RoleId,
                RoleName = coreRole.RoleName,
                Selected = coreRole.Selected,
                IsActive = coreRole.IsActive,
                Message = coreRole.Message,
                DateCreated= coreRole.DateCreated,
            };
        }
        #endregion

        #region Shoes
        public static CoreShoe MapShoe(ShoeViewModel shoe)
        {
            return new CoreShoe
            {
                ShoeId = shoe.ShoeId,
                NickName = shoe.NickName,
                DateCreated = shoe.DateCreated,
                Message = shoe.Message,
                IsActive = shoe.IsActive,
                Size = shoe.Size,
                FootOption = new CoreFootOption
                {
                    FootOptionId = shoe.FootOptionId,
                    Name = shoe.FootOptionName
                },
                ShoeCollection = new CoreShoeCollection
                {
                    ShoeCollectionId = shoe.ShoeCollectionId,
                }
            };
        }

        public static ShoeViewModel MapShoe(CoreShoe shoe)
        {
            return new ShoeViewModel
            {
                ShoeId = shoe.ShoeId,
                NickName = shoe.NickName,
                DateCreated = shoe.DateCreated,
                Message = shoe.Message,
                IsActive = shoe.IsActive,
                Size = shoe.Size,
                FootOptionId = shoe.FootOption.FootOptionId,
                FootOptionName = shoe.FootOption.Name,
                ShoeCollectionId = shoe.ShoeCollection.ShoeCollectionId,
                ShoeCollectionDropDown = shoe.ShoeCollectionDropDown,
                FootOptionDropDown = shoe.ShoeCollectionDropDown,
            };
        }
        #endregion

        #region ShoeCollections
        public static async Task<CoreShoeCollection> MapShoeCollection(ShoeCollectionViewModel shoeCollection)
        {
            var coreShoeCollection = new CoreShoeCollection
            {
                ShoeCollectionId = shoeCollection.ShoeCollectionId,
                DateCreated = shoeCollection.DateCreated,
                IsActive = shoeCollection.IsActive,
                NickName = shoeCollection.NickName,
                Message = shoeCollection.Message,
                IsEditable = shoeCollection.IsEditable,
                Model = new CoreModel
                {
                    ModelId = shoeCollection.ModelId,
                    Name = shoeCollection.ModelName,
                },
                User = new CoreUser
                {
                    UserId = shoeCollection.UserId,
                }
            };

            if (shoeCollection.ManufacturerId > 0)
            {
                coreShoeCollection.Model.Manufacturer = new CoreManufacturer
                {
                    ManufacturerId = shoeCollection.ManufacturerId,
                };
            }

            if (shoeCollection.Shoes is not null)
            {
                coreShoeCollection.Shoes = [];

                for (int i = 0; i < shoeCollection.Shoes.Count; i++)
                {
                    coreShoeCollection.Shoes.Add(MapShoe(shoeCollection.Shoes[i]));
                }
            }

            if (shoeCollection.Files is not null)
            {
                coreShoeCollection.Files = [];

                for(int i = 0; i < shoeCollection.Files.Count; i++)
                {
                    coreShoeCollection.Files.Add(await MapFile(shoeCollection.Files[i]));
                }
            }

            return coreShoeCollection;
        }

        public static ShoeCollectionViewModel MapShoeCollection(CoreShoeCollection shoeCollection)
        {
            var shoeCollectionViewModel = new ShoeCollectionViewModel
            {
                ShoeCollectionId = shoeCollection.ShoeCollectionId,
                DateCreated = shoeCollection.DateCreated,
                IsActive = shoeCollection.IsActive,
                NickName = shoeCollection.NickName,
                ModelId = shoeCollection.Model.ModelId,
                ModelName = shoeCollection.Model.Name,
                ManufacturerId = shoeCollection.Model.Manufacturer is not null ? shoeCollection.Model.Manufacturer.ManufacturerId : 0,
                ManufacturerName = shoeCollection.Model.Manufacturer is not null ? shoeCollection.Model.Manufacturer.ManufacturerName : null,
                Message = shoeCollection.Message,
                UserId = shoeCollection.User.UserId,
                UserDisplayName = shoeCollection.User.FirstName,
                ModelDropDownList = shoeCollection.ModelDropDownList,
                IsEditable = shoeCollection.IsEditable,
                PurchaseId = shoeCollection.PurchaseId,
            };

            if (shoeCollection.Files is not null)
            {
                shoeCollectionViewModel.Files = [];

                for (int i = 0; i < shoeCollection.Files.Count; i++)
                {
                    shoeCollectionViewModel.Files.Add(MapFile(shoeCollection.Files[i]));
                }
            }

            if (shoeCollection.PrimaryPicture is not null)
            {
                shoeCollectionViewModel.PrimaryPhoto = MapFile(shoeCollection.PrimaryPicture);
            }

            if (shoeCollection.Shoes is not null)
            {
                shoeCollectionViewModel.Shoes = [];

                for(int i = 0; i < shoeCollection.Shoes.Count; i++)
                {
                    shoeCollectionViewModel.Shoes.Add(MapShoe(shoeCollection.Shoes[i]));
                }
            }

            if (shoeCollection.ManufacturerDropDownList is not null)
            {
                shoeCollection.ManufacturerDropDownList = [];

                for (int i = 0; i < shoeCollection.ManufacturerDropDownList.Count; i++)
                {
                    shoeCollectionViewModel.ManufacturerDropDownList.Add(MapManufacturer(shoeCollection.ManufacturerDropDownList[i]));
                }
            }

            return shoeCollectionViewModel;
        }
        #endregion

        #region Users
        public static CoreUser MapUser(RegisterViewModel model)
        {
            return new CoreUser
            {
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Password = model.Password,
                PhoneNumber = model.PhoneNumber,
                DateCreated = model.DateCreated,
                Message = model.Message,
                IsActive = model.IsActive
            };
        }

        public static CoreUser MapUser(LoginViewModel model)
        {
            return new CoreUser
            {
                Email = model.Email,
                Password = model.Password
            };
        }

        public static CoreUser MapUser(UserViewModel apiUser)
        {
            var coreUser = new CoreUser
            {
                UserId = apiUser.UserId,
                Email = apiUser.Email,
                FirstName = apiUser.FirstName,
                LastName = apiUser.LastName,
                Password = apiUser.Password,
                PhoneNumber = apiUser.PhoneNumber,
                DateCreated = apiUser.DateCreated,
                IsActive = apiUser.IsActive,
                Message = apiUser.Message,
            };

            if (apiUser.Roles is not null)
            {
                coreUser.Roles = [];

                for (int i = 0; i < apiUser.Roles.Count; i++)
                {
                    coreUser.Roles.Add(MapRole(apiUser.Roles[i]));
                }
            }

            return coreUser;
        }

        public static UserViewModel MapUser(CoreUser coreUser)
        {
            return new UserViewModel
            {
                UserId = coreUser.UserId,
                Email = coreUser.Email,
                FirstName = coreUser.FirstName,
                LastName = coreUser.LastName,
                Password = coreUser.Password,
                PhoneNumber = coreUser.PhoneNumber,
                Token = coreUser.Token,
                RefreshToken = coreUser.RefreshToken,
                DateCreated = coreUser.DateCreated,
                IsActive = coreUser.IsActive,
                Message = coreUser.Message,
            };
        }
        #endregion
        #endregion
    }
}
