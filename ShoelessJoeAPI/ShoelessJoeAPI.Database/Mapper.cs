using ShoelessJoeAPI.Core.CoreModels;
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
        public static Activity MapActivity(int? userId, int? role, List<string> items, int? footOptionId = null, int? manufacturerId = null, int? modelId = null, int? shoeId = null, int? shoeCollectionId = null)
        {
            var dataActivity = new Activity
            {
                UserId = userId,
                RoleId = role,
                FootOptionId = footOptionId,
                ManufacturerId = manufacturerId,
                ModelId = modelId,
                ShoeId = shoeId,
                ShoeCollectionId = shoeCollectionId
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

        public static Activity MapActivity (CoreActivity activity)
        {
            if (activity is null)
            {
                return null;
            }
            var dataActivity = new Activity
            {
                ActivityId = activity.ActivityId,
                CreatedAt = activity.CreatedAt,
                UserId = activity.UserId,
                RoleId = activity.RoleId,
                Description = activity.Description
            };
            return dataActivity;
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
                UserId = activity.UserId,
                RoleId = activity.RoleId,
                Description = activity.Description,
            };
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
                IsActive = footOption.IsActive
            };

            // TODO: Add  shoes if needed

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
                IsActive = manufacturer.IsActive
            };

            //TODO: Add models if needed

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
                IsActive = manufacturer.IsActive
            };

            //TODO: Add models if needed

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
                ManufacturerId = model.ManufacturerId,
                Manufacturer = MapManufacturer(model.Manufacturer)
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

            return coreModel;
        }
        #endregion

        #region Roles
        public static Role MapRole(CoreRole role)
        {
            if (role is null)
            {
                return null;
            }

            return new Role
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected,
                IsActive = role.IsActive
            };
        }

        public static CoreRole MapRole(Role role)
        {
            if (role is null)
            {
                return null;
            }

            return new CoreRole
            {
                RoleId = role.RoleId,
                RoleName = role.RoleName,
                Selected = role.Selected,
                IsActive = role.IsActive
            };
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
                FootOptionId = shoe.FootOptionId,
                ShoeCollectionId = shoe.ShoeCollectionId
            };

            if (shoe.Activities is not null)
            {
                dataShoe.Activities = [];

                for (int i = 0; shoe.Activities.Count > 0; i++)
                {
                    dataShoe.Activities.Add(MapActivity(shoe.Activities[i]));
                }
            }

            //TODO: Add purchase shoes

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
                IsActive = shoe.IsActive,
                FootOptionId = shoe.FootOptionId,
                FootOption = MapFootOption(shoe.FootOption),
                ShoeCollectionId = shoe.ShoeCollectionId,
                ShoeCollection = MapShoeCollection(shoe.ShoeCollection)
            };

            if (shoe.Activities is not null)
            {
                coreShoe.Activities = [];

                for (int i = 0; i < shoe.Activities.Count; i++)
                {
                    coreShoe.Activities.Add(MapActivity(shoe.Activities[i]));
                }
            }

            //TODO: Add purchase shoes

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
                ModelId = shoeCollection.ModelId,
                UserId = shoeCollection.UserId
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

            //TODO: Add Files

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
                IsActive = shoeCollection.IsActive,
                ModelId = shoeCollection.ModelId,
                Model = MapModel(shoeCollection.Model),
                UserId = shoeCollection.UserId,
                User = MapUser(shoeCollection.User)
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

            //TODO: Add Files

            return coreShoeCollection;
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
            };

            if (user.Roles is not null)
            {
                dataUser.Roles = [];

                for (int i = 0; i < user.Roles.Count; i++)
                {
                    dataUser.Roles.Add(MapRole(user.Roles[i]));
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
                PhoneNumber = user.PhoneNumber
            };

            if (user.Roles is not null)
            {
                coreUser.Roles = [];
                for (int i = 0; i < user.Roles.Count; i++)
                {
                    coreUser.Roles.Add(MapRole(user.Roles[i]));
                }
            }

            return coreUser;
        }
        #endregion
    }
}
