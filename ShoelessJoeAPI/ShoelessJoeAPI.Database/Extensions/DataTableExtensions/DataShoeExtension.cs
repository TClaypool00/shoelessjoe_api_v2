using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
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
                    //BSA Rule: Do not pull shoes or files
                }
            };
        }

        public static Expression<Func<Shoe, Shoe>> GetMultiExpression()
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
                    Name = s.FootOption.Name,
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
