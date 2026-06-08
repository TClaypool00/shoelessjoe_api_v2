using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.App_Code;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.App.Controllers.Helpers;
using ShoelessJoeAPI.Core.IServices;

namespace ShoelessJoeAPI.App.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    [UserIsValid]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 401)]
    [ProducesResponseType(typeof(string), 404)]
    [ProducesResponseType(typeof(string), 500)]
    public class FootOptionsController(IFootOptionService footOptionService) : ControllerHelper
    {
        #region Private Fields
        private readonly IFootOptionService _footOptionService = footOptionService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<FootOptionViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, bool? isActive = null, DateTime? dateCreated = null)
        {
            var coreFootOptions = await _footOptionService.GetAllAsync(index, search, isActive, dateCreated);

            var apiFootOptions = new List<FootOptionViewModel>();

            for (int i = 0; i < coreFootOptions.Count; i++)
            {
                apiFootOptions.Add(APIMapper.MapFootOption(coreFootOptions[i]));
            }

            return Ok(apiFootOptions);
        }

        [HttpGet("Active")]
        [ProducesResponseType(typeof(List<FootOptionViewModel>), 200)]
        public Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, DateTime? dateCreated = null)
        {
            return GetAllAsync(index, search, true, dateCreated);
        }

        [AdminAtrribute]
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(FootOptionViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var coreFootOption = await _footOptionService.GetByIdAsync(id);

            var footOptionViewModel = APIMapper.MapFootOption(coreFootOption);

            return Ok(footOptionViewModel);
        }
        #endregion

        #region POST Methods
        [AdminAtrribute]
        [HttpPost]
        [ProducesResponseType(typeof(FootOptionViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] FootOptionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreFootOption = APIMapper.MapFootOption(model);

            coreFootOption = await _footOptionService.CreateAsync(coreFootOption);

            var footOptionViewModel = APIMapper.MapFootOption(coreFootOption);

            return Ok(footOptionViewModel);
        }
        #endregion

        #region PUT Methods
        [AdminAtrribute]
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(FootOptionViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] FootOptionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            model.FootOptionId = id;

            var coreFootOption = APIMapper.MapFootOption(model);

            coreFootOption = await _footOptionService.UpdateAsync(coreFootOption);

            var footOptionViewModel = APIMapper.MapFootOption(coreFootOption);

            return Ok(footOptionViewModel);
        }
        #endregion

        #region DELETE Methods
        [AdminAtrribute]
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _footOptionService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
