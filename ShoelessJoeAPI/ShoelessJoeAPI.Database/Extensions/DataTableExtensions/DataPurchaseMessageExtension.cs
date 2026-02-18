using Microsoft.EntityFrameworkCore;
using ShoelessJoeAPI.DataAccess.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions
{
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

        #region Expressions
        public static Expression<Func<PurchaseMessage, PurchaseMessage>> GetExpression()
        {
            return pm => new PurchaseMessage
            {
                PurchaseMessageId = pm.PurchaseMessageId,
                Message = pm.Message,
                DateCreated = pm.DateCreated,
                IsActive = pm.IsActive,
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
