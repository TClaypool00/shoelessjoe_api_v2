using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the ShoeCollection table including expressions and any commonly used queries.
    /// </summary>
    public static class DataShoeCollectionExtension
    {
        #region Public Methods
        public static Task<bool> ShoeCollectionExistsAsync(this DbSet<ShoeCollection> shoeCollections, int shoeCollectionId, int userId)
        {
            return shoeCollections.AnyAsync(sc => sc.ShoeCollectionId == shoeCollectionId && sc.UserId == userId);
        }

        public static Task<bool> ShoeCollectionExistsAsync(this DbSet<ShoeCollection> shoeCollections, string nickName, int userId)
        {
            return shoeCollections.AnyAsync(sc => sc.NickName == nickName && sc.UserId == userId);
        }

        public static Task<bool> ShoeCollectionExistsAsync(this DbSet<ShoeCollection> shoeCollections, string nickName, int userId, int shoeCollectionId)
        {
            return shoeCollections.AnyAsync(sc => sc.NickName == nickName && sc.UserId == userId && sc.ShoeCollectionId != shoeCollectionId);
        }

        public static Task<bool> ShoeCollectionExistsAsync(this DbSet<ShoeCollection> shoeCollections, int shoeCollectionId)
        {
            return shoeCollections.AnyAsync(sc => sc.ShoeCollectionId == shoeCollectionId);
        }

        public static Task<int> GetShoeCollectionIdAsync(this DbSet<ShoeCollection> shoeCollections, int modelId, int userId)
        {
            return shoeCollections
                .Where(a => a.ModelId == modelId && a.UserId == userId)
                .Select(b => b.ShoeCollectionId)
                .FirstOrDefaultAsync();
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<ShoeCollection> shoeCollections, int shoeCollectionId)
        {
            return shoeCollections
                .Where(sc => sc.ShoeCollectionId == shoeCollectionId)
                .Select(sc => sc.DateCreated)
                .FirstOrDefaultAsync();
        }

        public static Task<List<SelectListItem>> GetShoeCollectionDropDown(this DbSet<ShoeCollection> shoeCollections, int takeValue, int userId)
        {
            return shoeCollections
                .Where(a => a.UserId == userId)
                .Select(b => new SelectListItem
                {
                    Value = b.ShoeCollectionId.ToString(),
                    Text = b.NickName,
                })
                .Take(takeValue)
                .ToListAsync();
        }

        #region Expression Methods
        public static Expression<Func<ShoeCollection, ShoeCollection>> GetFullShoeCollectionExpression(int userId)
        {
            return s => new ShoeCollection
            {
                ShoeCollectionId = s.ShoeCollectionId,
                DateCreated = s.DateCreated,
                NickName = s.NickName,
                IsActive = s.IsActive,
                IsEditable = s.User.UserId == userId,
                User = new User
                {
                    UserId = s.User.UserId,
                    FirstName = s.User.FirstName,
                    LastName = s.User.LastName
                },
                Model = new Model
                {
                    ModelId = s.Model.ModelId,
                    Name = s.Model.Name,
                    Manufacturer = new Manufacturer
                    {
                        ManufacturerId = s.Model.Manufacturer.ManufacturerId,
                        ManufacturerName = s.Model.Manufacturer.ManufacturerName,
                    }
                }
            };
        }

        public static Expression<Func<ShoeCollection, ShoeCollection>> GetMultiExpression(int userId)
        {
            return s => new ShoeCollection
            {
                ShoeCollectionId = s.ShoeCollectionId,
                DateCreated = s.DateCreated,
                IsActive = s.IsActive,
                NickName = s.NickName,
                ShoeCount = s.Shoes.Count,
                PurchaseId = userId == s.User.UserId ? null : s.Shoes
                    .SelectMany(shoe => shoe.PurchaseShoes)
                    .Where(purchaseShoe => purchaseShoe.Purchase.BuyerId == userId)
                    .Select(purchaseShoe => (int?)purchaseShoe.PurchaseId)
                    .FirstOrDefault(),
                User = new User
                {
                    UserId = s.User.UserId,
                    FirstName = s.User.FirstName,
                    LastName = s.User.LastName
                },
                Model = new Model
                {
                    ModelId = s.Model.ModelId,
                    Name = s.Model.Name,
                },
                PrimaryPicture = s.Files
                .Where(a => a.IsPrimaryPhoto == true)
                .Select(b => new DataModels.File
                {
                    FileId = b.FileId,
                    FileName = b.FileName,
                    Height = b.Height,
                    Width = b.Width,
                    ImageURL = $"files/{b.FileId}/image",
                    IsPrimaryPhoto = b.IsPrimaryPhoto,
                })
                .FirstOrDefault()
            };
        }
        #endregion
        #endregion
    }
}
