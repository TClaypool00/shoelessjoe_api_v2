using ShoelessJoeAPI.App.APIModels.Interfaces;
using ShoelessJoeAPI.App.App_Code.DataValidations;

namespace ShoelessJoeAPI.App.APIModels.PostModels
{
    public class RefreshTokenViewModel : IRefreshToken
    {
        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength(5000)]
        public string Token { get; set; }

        [ShoelessJoeRequired]
        [ShoelessJoeMaxLength]
        public string RefreshToken { get; set; }
    }
}
