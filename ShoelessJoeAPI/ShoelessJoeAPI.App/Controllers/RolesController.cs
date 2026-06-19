using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.APIModels.PagesModels;
using ShoelessJoeAPI.App.App_Code;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.App.Controllers.Helpers;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.Core.Parameters;

namespace ShoelessJoeAPI.App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [AdminAtrribute]
    [UserIsValid]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 401)]
    [ProducesResponseType(typeof(string), 404)]
    [ProducesResponseType(typeof(string), 500)]
    public class RolesController(IRoleService roleService) : ControllerHelper
    {
        #region Private Fields
        private readonly IRoleService _roleService = roleService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(RoleViewModelsAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] BaseParameters parameters)
        {
            var coreRolesAndPages = await _roleService.GetAllAsync(parameters);
            var roleViewModels = new List<RoleViewModel>();

            for (int i = 0; i < coreRolesAndPages.Item1.Count; i++)
            {
                roleViewModels.Add(APIMapper.MapRole(coreRolesAndPages.Item1[i]));
            }

            return Ok(new RoleViewModelsAndPages(roleViewModels, coreRolesAndPages.Item2));
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(RoleViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var coreRole = await _roleService.GetByIdAsync(id);

            var roleViewModel = APIMapper.MapRole(coreRole);

            return Ok(roleViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(RoleViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] RoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreRole = APIMapper.MapRole(model);

            coreRole = await _roleService.CreateAsync(coreRole);

            var roleViewModel = APIMapper.MapRole(coreRole);

            return Ok(roleViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(RoleViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] RoleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            model.RoleId = id;

            var coreRole = APIMapper.MapRole(model);

            coreRole = await _roleService.UpdateAsync(coreRole);

            var roleViewModel = APIMapper.MapRole(coreRole);

            return Ok(roleViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _roleService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
