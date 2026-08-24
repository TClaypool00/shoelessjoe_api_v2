using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;
using System.Linq.Expressions;
using static ShoelessJoeAPI.DataAccess.Extensions.IConfigurationExtension;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the Shoe table including expressions and any commonly used queries.
    /// </summary>
    public static class DataShoeExtension
    {
        #region Public Methods
        #region Extension Methods
        public static Task<bool> ShoeExistsAsync(this DbSet<Shoe> shoes, int id)
        {
            return shoes.AnyAsync(a => a.ShoeId == id);
        }

        public static Task<bool> ShoeExistsAsync(this DbSet<Shoe> shoes, decimal size, int footOptionId, int? id = null)
        {
            if (id.HasValue)
            {
                return shoes.AnyAsync(a => a.Size == size && a.FootOptionId == footOptionId && a.ShoeId != id.Value);
            }

            return shoes.AnyAsync(a => a.Size == size && a.FootOptionId == footOptionId);
        }

        public static Task<bool> ShoeExistsAsync(this DbSet<Shoe> shoes, decimal size, int footOptionId, int shoeCollectionId, int? id = null)
        {
            if (id.HasValue)
            {
                return shoes.AnyAsync(a => a.Size == size && a.FootOptionId == footOptionId && a.ShoeCollectionId == shoeCollectionId && a.ShoeId != id.Value);
            }

            return shoes.AnyAsync(a => a.Size == size && a.FootOptionId == footOptionId && a.ShoeCollectionId == shoeCollectionId);
        }

        public static Task<bool> ShoeExistsAsync(this DbSet<Shoe> shoes, int shoeId, int userId)
        {
            return shoes.AnyAsync(a => a.ShoeId == shoeId && a.ShoeCollection.UserId == userId);
        }

        public static Task<bool> ShoeExistsAsync(this DbSet<Shoe> shoes, string nickName,  int userId)
        {
#pragma warning disable
            return shoes.AnyAsync(a => a.NickName.ToLower().Trim() == nickName.ToLower() && a.ShoeCollection.UserId == userId);
#pragma warning enable
        }

        public static Task<bool> ShoeExistsAsync(this DbSet<Shoe> shoes, string nickName, int userId, int id)
        {
#pragma warning disable
            return shoes.AnyAsync(a => a.NickName.ToLower().Trim() == nickName.ToLower() && a.ShoeCollection.UserId == userId && a.ShoeId == id);
#pragma warning enable
        }

        public static async Task<string> GetNewNickNameAsync(this DbSet<Shoe> shoes, int userId)
        {
            int shoeCount = await GetShoeCountByUserAsync(shoes, userId) + 1;

            return $"{Tables.Shoe} {shoeCount}";
        }

        public static Task<int> GetShoeCountByUserAsync(this DbSet<Shoe> shoes, int userId)
        {
            return shoes.CountAsync(a => a.ShoeCollection.UserId == userId);
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<Shoe> shoes, int id)
        {
            return shoes.Where(a => a.ShoeId == id).Select(a => a.DateCreated).FirstOrDefaultAsync();
        }
        #endregion

        public static async Task<List<string>> UpdateShoe(Shoe shoe, CoreShoe entity, IConfiguration configuration, ShoelessJoeDbContext context, List<string> changes)
        {
            if (shoe.Size != entity.Size)
            {
                changes.Add(configuration.CreateActvityMessage(nameof(entity.Size), shoe.Size, entity.Size));
                shoe.Size = entity.Size;
            }

            if (shoe.IsActive != entity.IsActive)
            {
                changes.Add(configuration.CreateActvityMessage(nameof(entity.IsActive), shoe.IsActive, entity.IsActive));
                shoe.IsActive = entity.IsActive;
            }

            if (!string.IsNullOrEmpty(entity.NickName) && entity.NickName != shoe.NickName)
            {
                if (await context.Shoes.ShoeExistsAsync(entity.NickName, entity.ShoeCollection.User.UserId, shoe.ShoeId))
                {
                    throw new ApplicationException(configuration.GetNickNameExistsMessage());
                }

                changes.Add(configuration.CreateActvityMessage(nameof(entity.NickName), shoe.NickName, entity.NickName));
                shoe.NickName = entity.NickName;
            }

            if (shoe.FootOptionId != entity.FootOption.FootOptionId)
            {
                if (!await context.FootOptions.FootOptionExistsAsync(entity.FootOption.FootOptionId))
                {
                    throw new ShoelessJoeNotFound(configuration.GetFootOptionNotFoundMessage());
                }

                string oldFootOptionName = await context.FootOptions.GetNameByFootOptionId(shoe.FootOptionId);
                string newFootOptionName = await context.FootOptions.GetNameByFootOptionId(entity.FootOption.FootOptionId);

                shoe.FootOptionId = entity.FootOption.FootOptionId;
                changes.Add(configuration.CreateActvityMessage(nameof(entity.FootOption), oldFootOptionName, newFootOptionName));
            }

            return changes;
        }
        #region Expressions
        public static Expression<Func<Shoe, Shoe>> GetFullShoe()
        {
            return s => new Shoe
            {
                ShoeId = s.ShoeId,
                Size = s.Size,
                IsActive = s.IsActive,
                DateCreated = s.DateCreated,
                FootOption = new FootOption
                {
                    FootOptionId = s.FootOption.FootOptionId,
                    Name = s.FootOption.Name
                },
                ShoeCollection = new ShoeCollection
                {
                    ShoeCollectionId = s.ShoeCollection.ShoeCollectionId,
                    DateCreated = s.ShoeCollection.DateCreated,
                    IsActive = s.ShoeCollection.IsActive,
                    Model = new Model
                    {
                        ModelId = s.ShoeCollection.Model.ModelId,
                        Name = s.ShoeCollection.Model.Name,
                        Manufacturer = new Manufacturer
                        {
                            ManufacturerId = s.ShoeCollection.Model.Manufacturer.ManufacturerId,
                            ManufacturerName = s.ShoeCollection.Model.Manufacturer.ManufacturerName
                        }
                    },
                    User = new User
                    {
                        UserId = s.ShoeCollection.User.UserId,
                        FirstName = s.ShoeCollection.User.FirstName,
                        LastName = s.ShoeCollection.User.LastName,
                    }
                    //BSA Rule: Do not pull shoes or files
                }
            };
        }

        public static Expression<Func<Shoe, Shoe>> GetMultiExpression()
        {
            return s => new Shoe
            {
                ShoeId = s.ShoeId,
                NickName = s.NickName,
                Size = s.Size,
                IsActive = s.IsActive,
                DateCreated = s.DateCreated,
                FootOption = new FootOption
                {
                    FootOptionId = s.FootOption.FootOptionId,
                    Name = s.FootOption.Name,
                },
                ShoeCollection = new ShoeCollection
                {
                    ShoeCollectionId = s.ShoeCollection.ShoeCollectionId
                }
            };
        }

        public static Expression<Func<Shoe, Shoe>> GetAllExpression()
        {
            return s => new Shoe
            {
                ShoeId = s.ShoeId,
                Size = s.Size,
                IsActive = s.IsActive,
                DateCreated = s.DateCreated
            };
        }
        #endregion
        #endregion
    }
}
