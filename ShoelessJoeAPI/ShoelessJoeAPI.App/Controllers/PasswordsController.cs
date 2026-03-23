using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.APIModels.PostModels;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.App.Controllers.Helpers;
using ShoelessJoeAPI.Core.IServices;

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
    public class PasswordsController(IUserService userService) : ControllerHelper
    {
        #region Private Fields
        private readonly IUserService _userService = userService;
        #endregion

        #region POST Methods
        [HttpPost("Submit")]
        [AllowAnonymous]
        public async Task<ActionResult> SubmitChangePasswordRequest([FromBody] EmailViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var message = await _userService.SubmitChangePasswordRequestAsync(model.Email);

            return Ok(message);
        }
        #endregion

        #region PUT Methods
        [HttpPut("Change/{userId}")]
        public async Task<ActionResult> ChangePasswordAsync(int userId, [FromBody] PasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            string message = await _userService.ChangePasswordAsync(userId, model.CurrentPassword, model.NewPassword);

            return Ok(message);
        }

        [HttpPut("Forgot/{token}")]
        [AllowAnonymous]    
        public async Task<ActionResult> ChangePasswordAsync(string token, [FromBody] PasswordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var message = await _userService.ChangePasswordAsync(token, model.CurrentPassword, model.NewPassword);

            return Ok(message);
        }
        #endregion
    }
}
