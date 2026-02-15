using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataPurchaseExtension
    {
        #region Public Methods
        public static Task<bool> PurchaseExistsAsync(this DbSet<Purchase> purchases, int purchaseId)
        {
            return purchases.AnyAsync(p => p.PurchaseId == purchaseId);
        }

        public static Task<bool> PurchaseExist(this DbSet<Purchase> purchases, int pruchaseId, int userId)
        {
            return purchases.AnyAsync(p => p.PurchaseId == pruchaseId && (p.BuyerId == userId || p.PurchaseShoes.Any(b => b.Shoe.ShoeCollection.UserId == userId)));
        }
        #endregion
    }
}
