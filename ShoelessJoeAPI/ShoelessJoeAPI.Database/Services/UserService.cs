using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ShoelessJoeAPI.Core.CoreModels;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.DataModels;
using ShoelessJoeAPI.DataAccess.Extensions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;
using ShoelessJoeAPI.DataAccess.Extensions.TableExtensionsMessages;

namespace ShoelessJoeAPI.DataAccess.Services
{
    public class UserService(ShoelessJoeDbContext context, IConfiguration configuration) : ServiceHelper(context, configuration), IUserService
    {
        #region Public Properties
        public string NoEntitiesFoundMessage => _configuration.GetNoUsersFoundMessage();

        public string EntityNotFoundMessage => _configuration.GetUserNotFoundMessage();

        public string EntityCreatedMessage => _configuration.GetUserCreatedMessage();

        public string EntityUpdatedMessage => _configuration.GetUserUpdatedMessage();

        public string UserExistsByPhoneNumber => _configuration.GePhoneNumberExistsMessage();

        public string UserExistsByEmail => _configuration.GetEmailExistsMessage();
        #endregion

        #region Public Methods
        public async Task<CoreUser> CreateAsync(CoreUser entity)
        {
            var dataUser = Mapper.MapUser(entity);

            await _context.Users.AddAsync(dataUser);
            await SaveAsync();

            entity.UserId = dataUser.UserId;

            return entity;
        }

        public Task<bool> ExistsByEmail(string email, int? id = null)
        {
            if (string.IsNullOrEmpty(email))
            {
                throw new ArgumentNullException(nameof(email));
            }

            if (id.HasValue)
            {
#pragma warning disable
                return _context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower() && x.UserId != id.Value);
#pragma warning enable
            }

#pragma warning disable
            return _context.Users.AnyAsync(x => x.Email.ToLower() == email.ToLower());
#pragma warning enable
        }

        public Task<bool> ExistsByIdAsync(int id)
        {
            return _context.Users.AnyAsync(x => x.UserId == id);
        }

        public Task<bool> ExistsByPhoneNumber(string phoneNumber, int? id = null)
        {
            if (string.IsNullOrEmpty(phoneNumber))
            {
                throw new ArgumentNullException(nameof(phoneNumber));
            }

            if (id.HasValue)
            {
#pragma warning disable
                return _context.Users.AnyAsync(x => x.PhoneNumber.ToLower() == phoneNumber.ToLower() && x.UserId != id.Value);
#pragma warning enable
            }

#pragma warning disable
            return _context.Users.AnyAsync(x => x.PhoneNumber.ToLower() == phoneNumber.ToLower());
        }

        public Task<List<CoreUser>> GetAllAsync(int? index = null)
        {
            return GetAllAsync(index, null);
        }

        public async Task<List<CoreUser>> GetAllAsync(int? index = null, string search = null)
        {
            search ??= string.Empty;
            List<User> users;

            ConfigureIndex(index);

            if (search == string.Empty)
            {
                users = await _context.Users
                    .Select(DataUserExtension.GetExpression())
                    .Take(_configuration.GetStandardTakeValue())
                    .Skip(_index)
                    .ToListAsync();
            }
            else
            {
                search = search.ToLower();

                users = await _context.Users
                    .Select(DataUserExtension.GetExpression())
#pragma warning disable
                    .Where(a => a.FirstName.ToLower().Contains(search) || a.LastName.ToLower().Contains(search))
#pragma warning enable
                    .Take(_configuration.GetStandardTakeValue())
                    .Skip(_index)
                    .ToListAsync();
            }

            if (users.Count == 0)
            {
                return null;
            }

            var coreUsers = new List<CoreUser>();

            for (int i = 0; i < users.Count; i++)
            {
                coreUsers.Add(Mapper.MapUser(users[i]));
            }

            return coreUsers;
        }

        public async Task<CoreUser> GetByIdAsync(int id)
        {
            var dataUser = await _context.Users.GetUserById(id);

            return Mapper.MapUser(dataUser);
        }

        public async Task<CoreUser> UpdateAsync(CoreUser entity)
        {
            var dataUser = await _context.Users.FindAsync(entity.UserId);

            dataUser.FirstName = entity.FirstName;
            dataUser.LastName = entity.LastName;
            dataUser.Email = entity.Email;
            entity.PhoneNumber = entity.PhoneNumber;

            await SaveAsync();

            return entity;
        }
        #endregion
    }
}
