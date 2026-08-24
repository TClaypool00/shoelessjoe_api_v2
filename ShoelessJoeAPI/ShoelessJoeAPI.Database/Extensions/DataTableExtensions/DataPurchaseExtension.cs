using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the Purchase table in the database. These methods are used to perform common operations on the Purchase table, such as checking if a purchase exists, getting the date created for a purchase, and getting expressions for multi and single purchase queries.
    /// </summary>
    public static class DataPurchaseExtension
    {
        #region Public Methods
        #region Extension Methods
        public static Task<bool> PurchaseExistsAsync(this DbSet<Purchase> purchases, int purchaseId)
        {
            return purchases.AnyAsync(p => p.PurchaseId == purchaseId);
        }

        public static Task<bool> PurchaseExistsAsync(this DbSet<Purchase> purchases, int pruchaseId, int userId)
        {
            return purchases.AnyAsync(p => p.PurchaseId == pruchaseId && (p.BuyerId == userId || p.PurchaseShoes.Any(b => b.Shoe.ShoeCollection.UserId == userId)));
        }

        public static Task<bool> PurchaseExistsAsync(this DbSet<Purchase> purchases, string nickName, int userId)
        {
#pragma warning disable
            return purchases.AnyAsync(p => p.NicName.ToLower().Trim() == nickName.ToLower() && p.BuyerId == userId);
#pragma warning restore
        }

        public static Task<bool> PurchaseExistsAsync(this DbSet<Purchase> purchases, string nickName, int userId, int purchaseId)
        {
#pragma warning disable
            return purchases.AnyAsync(p => p.NicName.ToLower().Trim() == nickName.ToLower() && p.BuyerId == userId && p.PurchaseId != purchaseId);
#pragma warning restore
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<Purchase> purchases, int purchaseId)
        {
            return purchases.Where(p => p.PurchaseId == purchaseId).Select(p => p.DateCreated).FirstOrDefaultAsync();
        }
        #endregion

        #region Expressons
        public static Expression<Func<Purchase, Purchase>> GetMultiExpression()
        {
            return p => new Purchase
            {
                PurchaseId = p.PurchaseId,
                IsActive = p.IsActive,
                NicName = p.NicName,
                DateCreated = p.DateCreated,
                DatePurchased = p.DatePurchased,
                Seller = new User
                {
                    UserId = p.PurchaseShoes.Select(ps => ps.Shoe.ShoeCollection.UserId).FirstOrDefault(),
                },
                Buyer = new User
                {
                    UserId = p.Buyer.UserId,
                    FirstName = p.Buyer.FirstName,
                    LastName = p.Buyer.LastName
                }
            };
        }

        public static Expression<Func<Purchase, Purchase>> GetSingleExpression()
        {
            return p => new Purchase
            {
                PurchaseId = p.PurchaseId,
                IsActive = p.IsActive,
                DateCreated = p.DateCreated,
                DatePurchased = p.DatePurchased,
                Buyer = new User
                {
                    UserId = p.Buyer.UserId,
                    FirstName = p.Buyer.FirstName,
                    LastName = p.Buyer.LastName
                },
                Seller = p.PurchaseShoes.Select(ps => new User
                {
                    UserId = ps.Shoe.ShoeCollection.User.UserId,
                    FirstName = ps.Shoe.ShoeCollection.User.FirstName,
                    LastName = ps.Shoe.ShoeCollection.User.LastName
                })
                .FirstOrDefault()
            };
        }
        #endregion
        #endregion
    }
}
