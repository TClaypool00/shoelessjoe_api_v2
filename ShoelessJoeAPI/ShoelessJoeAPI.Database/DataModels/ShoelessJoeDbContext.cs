using Microsoft.EntityFrameworkCore;

namespace ShoelessJoeAPI.DataAccess.DataModels
{
    /// <summary>
    /// Represents the Entity Framework Core database context for the Shoeless Joe application, providing DbSet properties for each entity and configuring the database connection.
    /// </summary>
    /// <param name="options"></param>
    public class ShoelessJoeDbContext(DbContextOptions<ShoelessJoeDbContext> options) : DbContext(options)
    {
        #region Public Properties
        public DbSet<BlacklistedAccessToken> BlacklistedAccessTokens { get; set; }
        public DbSet<DescriptionItem> DescriptionItems { get; set; }
        public DbSet<File> Files { get; set; }
        public DbSet<FootOption> FootOptions { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<Model> Models { get; set; }
        public DbSet<PasswordChangeRequest> PasswordChangeRequests { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseMessage> PurchaseMessages { get; set; }
        public DbSet<PurchaseShoe> PurchaseShoes { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Shoe> Shoes { get; set; }
        public DbSet<ShoeCollection> ShoeCollections { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRole> UserRoles { get; set; }
        public DbSet<Activity> Activities { get; set; }
        #endregion

        #region Protected Methods
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySql(SecretConfig.ConnectionString, new MySqlServerVersion(SecretConfig.Version));
            }
        }
        #endregion
    }
}
