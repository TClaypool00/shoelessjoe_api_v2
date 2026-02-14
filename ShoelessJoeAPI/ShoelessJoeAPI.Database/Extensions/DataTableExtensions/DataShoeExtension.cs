using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataShoeExtension
    {
        #region Public Methods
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
                        LastName = s.ShoeCollection.User.LastName
                    },
                    //TODO: May need to pull files
                    //Files = null
                }
            };
        }
        #endregion
        #endregion
    }
}
