using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;
using static ShoelessJoeAPI.DataAccess.Extensions.IConfigurationExtension;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the PurchaseShoe table in the database. These methods are used to perform common operations on the PurchaseShoe table, such as checking if a record exists, getting the date created, and getting expressions for multi and single queries.
    /// </summary>
    public static class DataPurchaseShoeExtension
    {
        #region Public Methods
        public static Task<bool> PurchaseShoeExistsAsync(this DbSet<PurchaseShoe> purchaseShoes, int id)
        {
            return purchaseShoes.AnyAsync(a => a.PurchaseShoeId == id);
        }

        public static Task<bool> PurchaseShoeExistsAsync(this DbSet<PurchaseShoe> purchaseShoes, int purchaseShoeId, int userId)
        {
            return purchaseShoes.AnyAsync(a => a.PurchaseShoeId == purchaseShoeId && a.Shoe.ShoeCollection.UserId == userId);
        }

        public static Task<bool> PurchaseShoeExistsAsync(this DbSet<PurchaseShoe> purchaseShoes, int purchaseId, int shoeId, int purchaseShoeId)
        {
            return purchaseShoes.AnyAsync(a => a.PurchaseId == purchaseId && a.ShoeId == shoeId && a.PurchaseShoeId != purchaseShoeId);
        }

        public static Task<bool> PurchaseShoeExistsAsync(this DbSet<PurchaseShoe> purchaseShoes, string nickName, int userId)
        {
#pragma warning disable
            return purchaseShoes.AnyAsync(a => a.NicName.ToLower().Trim() == nickName.ToLower() && a.Purchase.BuyerId == userId);
#pragma warning enable
        }

        public static Task<bool> PurchaseShoeExistsAsync(this DbSet<PurchaseShoe> purchaseShoes, string nickName, int userId, int purchaseShoeId)
        {
#pragma warning disable
            return purchaseShoes.AnyAsync(a => a.NicName.ToLower().Trim() == nickName.ToLower() && a.Purchase.BuyerId == userId && a.PurchaseShoeId != purchaseShoeId);
#pragma warning enable
        }

        public static Task<bool> PurchaseShoeExistsByUserIdAsync(this DbSet<PurchaseShoe> purchaseShoes, int purchaseShoeId, int userId)
        {
            return purchaseShoes.AnyAsync(a => a.PurchaseShoeId == purchaseShoeId && (a.Shoe.ShoeCollection.UserId == userId || a.Purchase.BuyerId == userId));
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<PurchaseShoe> purchaseShoes, int id)
        {
            return purchaseShoes.Where(a => a.PurchaseShoeId == id).Select(a => a.DateCreated).FirstOrDefaultAsync();
        }

        public static async Task<string> CreateNewNickName(this DbSet<PurchaseShoe> purchaseShoes, int purchaseId)
        {
            int purchaseShoeCount = await purchaseShoes.CountAsync(a => a.PurchaseId == purchaseId) + 1;

            return $"{Tables.PurchaseShoe} {purchaseShoeCount}";
        }
        #region Expressions
        public static Expression<Func<PurchaseShoe, PurchaseShoe>> GetMultiExpressions()
        {
            return ps => new PurchaseShoe
            {
                PurchaseShoeId = ps.PurchaseShoeId,
                NicName = ps.Shoe.NickName,
                DateCreated = ps.DateCreated,
                IsActive = ps.IsActive,
                InPurchase = true,
                Purchase = new Purchase
                {
                    PurchaseId = ps.Purchase.PurchaseId,
                },
                Shoe = new Shoe
                {
                    ShoeId = ps.Shoe.ShoeId,
                    DateCreated = ps.Shoe.DateCreated,
                    ShoeCollection = new ShoeCollection
                    {
                        ShoeCollectionId = ps.Shoe.ShoeCollection.ShoeCollectionId,
                    },
                    FootOption = new FootOption
                    {
                        FootOptionId = ps.Shoe.FootOption.FootOptionId,
                        Name = ps.Shoe.FootOption.Name,
                    }
                }
            };
        }

        public static Expression<Func<PurchaseShoe, PurchaseShoe>> GetSellerMultiExpressions(int purchaseId)
        {
            return s => new PurchaseShoe
            {
                PurchaseShoeId = s.PurchaseShoeId,
                NicName = s.Shoe.NickName,
                DateCreated = s.DateCreated,
                IsActive = s.IsActive,
                PurchaseId = purchaseId,
                ShoeId = s.ShoeId,
                InPurchase = s.Purchase.PurchaseShoes.Any(a => a.PurchaseId == purchaseId),
                Purchase = new Purchase
                {
                    PurchaseId = s.Purchase.PurchaseId,
                },
                Shoe = new Shoe
                {
                    ShoeId = s.ShoeId,
                    DateCreated = s.DateCreated,
                    ShoeCollection = new ShoeCollection
                    {
                        ShoeCollectionId = s.Shoe.ShoeCollection.ShoeCollectionId,
                    },
                    FootOption = new FootOption
                    {
                        FootOptionId = s.Shoe.FootOption.FootOptionId,
                        Name = s.Shoe.FootOption.Name
                    }
                }
            };
        }

        public static Expression<Func<PurchaseShoe, PurchaseShoe>> GetSingleExpressions()
        {
            return ps => new PurchaseShoe
            {
                PurchaseShoeId = ps.PurchaseShoeId,
                DateCreated = ps.DateCreated,
                IsActive = ps.IsActive,
                Shoe = new Shoe
                {
                    ShoeId = ps.Shoe.ShoeId,
                    DateCreated = ps.Shoe.DateCreated,
                    FootOption = new FootOption
                    {
                        FootOptionId = ps.Shoe.FootOption.FootOptionId,
                        Name = ps.Shoe.FootOption.Name,
                    }
                },
                Purchase = new Purchase
                {
                    PurchaseId = ps.Purchase.PurchaseId,
                    DateCreated = ps.Purchase.DateCreated,
                    Buyer = new User
                    {
                        UserId = ps.Purchase.Buyer.UserId,
                        FirstName = ps.Purchase.Buyer.FirstName,
                        LastName = ps.Purchase.Buyer.LastName,
                    }
                }
            };
        }
        #endregion
        #endregion
    }
}
