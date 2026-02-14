using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    public static class DataShoeCollectionExtension
    {
        #region Public Methods
        public static Task<bool> ShoeCollectionExistsAsync(this DbSet<ShoeCollection> shoeCollections, int shoeCollectionId, int userId)
        {
            return shoeCollections.AnyAsync(sc => sc.ShoeCollectionId == shoeCollectionId && sc.UserId == userId);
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
        #endregion
    }
}
