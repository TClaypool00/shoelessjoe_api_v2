using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.APIModels.PagesModels;
using ShoelessJoeAPI.App.APIModels.PostModels;
using ShoelessJoeAPI.App.App_Code;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.App.Controllers.Helpers;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.Core.Parameters;
using ShoelessJoeAPI.DataAccess.CustomExceptions;
using ShoelessJoeAPI.DataAccess.Extensions.DataTableExtensions;

namespace ShoelessJoeAPI.App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [UserIsValid]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 401)]
    [ProducesResponseType(typeof(string), 404)]
    [ProducesResponseType(typeof(string), 500)]
    public class UsersController(IUserService userService) : ControllerHelper
    {
        #region Private Fields
        private readonly IUserService _userService = userService;
        #endregion

        #region GET Methods
        [HttpGet]
        [AdminAtrribute]
        [ProducesResponseType(typeof(UserViewModelsAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] BaseParameters parameters)
        {
            var coreUsersAndPages = await _userService.GetAllAsync(parameters);
            var apiUsers = new List<UserViewModel>();

            for (int i = 0; i < coreUsersAndPages.Item1.Count; i++)
            {
                apiUsers.Add(APIMapper.MapUser(coreUsersAndPages.Item1[i]));
            }

            return Ok(new UserViewModelsAndPages(apiUsers, coreUsersAndPages.Item2));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(UserViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var coreUser = await _userService.GetByIdAsync(id);

            var apiUser = APIMapper.MapUser(coreUser);

            return Ok(apiUser);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [AllowAnonymous]
        [OnlyAllowAnonymousUsers]
        public async Task<ActionResult> CreateAsync([FromBody] RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }


            var coreUser = APIMapper.MapUser(model);

            coreUser = await _userService.CreateAsync(coreUser);

            var apiUser = APIMapper.MapUser(coreUser);

            return Ok(apiUser);
        }

        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<ActionResult> LoginAsync([FromBody] LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreUser = APIMapper.MapUser(model);

            coreUser =  await _userService.LoginAsync(coreUser);

            var apiUser = APIMapper.MapUser(coreUser);

            return Ok(apiUser);
        }

        [HttpPost("RefreshAccessToken")]
        [AllowAnonymous]
        [AllowExpiredToken]
        public async Task<ActionResult> RefreshTokenAsync([FromBody] RefreshTokenViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            if (model.Token != HttpContext.GetToken())
            {
                throw new ShoelessJoeUnauthroized(_userService.UnAuthorizeMessage);
            }

            var tokenAndRefreshToken = await _userService.RefreshAccessToken(model.Token, model.RefreshToken);

            var refreshTokenModel = new RefreshTokenViewModel
            {
                Token = tokenAndRefreshToken.Item1,
                RefreshToken = tokenAndRefreshToken.Item2,
            };

            return Ok(refreshTokenModel);
        }

        [HttpPost("Logout")]
        public async Task<ActionResult> LogoutAsync([FromBody] RefreshTokenViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            string message = await _userService.LogoutAsync(model.Token, model.RefreshToken);

            return Ok(message);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] UserViewModel apiUser)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            apiUser.UserId = id;

            var coreUser = APIMapper.MapUser(apiUser);

            coreUser = await _userService.UpdateAsync(coreUser);

            var updatedApiUser = APIMapper.MapUser(coreUser);

            return Ok(updatedApiUser);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _userService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
    }
}
