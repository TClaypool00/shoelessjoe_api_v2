using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System.Linq.Expressions;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
    /// <summary>
    /// Extension methods for the PurchaseMessage data model. Includes methods for checking if a purchase message exists and retrieving the date created of a purchase message. Also includes an expression for selecting specific properties of a purchase message and its sender.
    /// </summary>
    public static class DataPurchaseMessageExtension
    {
        #region Public Methods
        public static Task<bool> PurchaseMessageExistsAsync(this DbSet<PurchaseMessage> purchaseMessages, int purchaseMessageId)
        {
            return purchaseMessages.AnyAsync(pm => pm.PurchaseMessageId == purchaseMessageId);
        }

        public static Task<bool> PurchaseMessageExistsAsync(this DbSet<PurchaseMessage> purchaseMessages, int purchaseMessageId, int userId)
        {
            return purchaseMessages.AnyAsync(pm => pm.PurchaseMessageId == purchaseMessageId && pm.SenderId == userId);
        }

        public static Task<DateTime> GetDateCreatedAsync(this DbSet<PurchaseMessage> purchaseMessages, int purchaseMessageId)
        {
            return purchaseMessages.Where(pm => pm.PurchaseMessageId == purchaseMessageId).Select(pm => pm.DateCreated).FirstOrDefaultAsync();
        }
        #region Expressions
        public static Expression<Func<PurchaseMessage, PurchaseMessage>> GetExpression()
        {
            return pm => new PurchaseMessage
            {
                PurchaseMessageId = pm.PurchaseMessageId,
                Message = pm.Message,
                DateCreated = pm.DateCreated,
                IsActive = pm.IsActive,
                Purchase = new Purchase
                {
                    PurchaseId = pm.Purchase.PurchaseId,
                },
                Sender = new User
                {
                    UserId = pm.Sender.UserId,
                    FirstName = pm.Sender.FirstName,
                    LastName = pm.Sender.LastName
                }
            };
        }
        #endregion
        #endregion
    }
}
