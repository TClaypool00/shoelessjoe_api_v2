using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataPurchaseShoeExtension
    {
        #region Public Methods
        public static Task<bool> PurchaseShoeExistsAsync(this DbSet<PurchaseShoe> purchaseShoes, int id)
        {
            return purchaseShoes.AnyAsync(a => a.PurchaseShoeId == id);
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<PurchaseShoe> purchaseShoes, int id)
        {
            return purchaseShoes.Where(a => a.PurchaseShoeId == id).Select(a => a.DateCreated).FirstOrDefaultAsync();
        }
        #region Expressions
        public static Expression<Func<PurchaseShoe, PurchaseShoe>> GetMultiExpressions()
        {
            return ps => new PurchaseShoe
            {
                PurchaseShoeId = ps.PurchaseShoeId,
                DateCreated = ps.DateCreated,
                IsActive = ps.IsActive,
                Shoe = new Shoe
                {
                    ShoeId = ps.Shoe.ShoeId,
                    Size = ps.Shoe.Size,
                    DateCreated = ps.Shoe.DateCreated,
                    IsActive = ps.Shoe.IsActive,
                    FootOption = new FootOption
                    {
                        FootOptionId = ps.Shoe.FootOption.FootOptionId,
                        Name = ps.Shoe.FootOption.Name,
                    }
                }
            };
        }
        #endregion
        #endregion
    }
}
