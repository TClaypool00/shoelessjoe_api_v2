using ShoelessJoeAPI.Core.CoreModels.Interfaces;

namespace ShoelessJoeAPI.Core.CoreModels
{
    /// <summary>
    /// CoreUser represents a user of the application. It contains properties for the user's first name, last name, email, password, phone number, and other relevant information. It also contains navigation properties for the user's activities, purchases, roles, shoe collections, and purchase messages.
    /// </summary>
    public class CoreUser : ICoreMessage
    {
        #region Private Fields
        private string _firstName;
        private string _lastName;
        private string _email;
        private string _password;
        private string _phoneNumber;
        private string _displayName;
        #endregion

        #region Public Properties
        public int UserId { get; set; }

        public string FirstName
        {
            get
            {
                if (string.IsNullOrEmpty(_firstName))
                {
                    return null;
                }

                return _firstName.Trim();
            }
            set
            {
                _firstName = value;
            }
        }

        public string LastName
        {
            get
            {
                if (string.IsNullOrEmpty(_lastName))
                {
                    return null;
                }
                return _lastName.Trim();
            }
            set
            {
                _lastName = value;
            }
        }

        public string Email
        {
            get
            {
                if (string.IsNullOrEmpty(_email))
                {
                    return null;
                }

                return _email.ToLower().Trim();
            }
            set
            {
                _email = value;
            }
        }

        public string Password
        {
            get
            {
                if (string.IsNullOrEmpty(_password))
                {
                    return null;
                }
                return _password.Trim();
            }
            set
            {
                _password = value;
            }
        }

        public string PhoneNumber
        {
            get
            {
                if (string.IsNullOrEmpty(_phoneNumber))
                {
                    return null;
                }

                return _phoneNumber.Trim();
            }
            set
            {
                _phoneNumber = value;
            }
        }

        public string DisplayName
        {
            get
            {
                _displayName = FirstName;

                if (_displayName is not null && !string.IsNullOrEmpty(LastName))
                {
                    _displayName += LastName[0];
                }

                return _displayName;
            }
        }

        public string Message { get; set; }
        public string Token { get; set; }
        public string RefreshToken { get; set; }
        public DateTime DateCreated { get; set; }
        public bool IsActive { get; set; }

        #region Lists
        public List<CoreActivity> Activities { get; set; }
        //public List<PasswordChangeRequest> PasswordChangeRequests { get; set; }
        public List<CorePurchase> Purchases { get; set; }
        public List<CoreRole> Roles { get; set; }
        //public List<RefreshToken> RefreshTokens { get; set; }
        public List<CoreShoeCollection> ShoeCollections { get; set; }
        public List<CoreUserRole> UserRoles { get; set; }
        public List<CorePurchaseMessage> PurchaseMessages { get; set; }
        #endregion
        #endregion
    }
}
