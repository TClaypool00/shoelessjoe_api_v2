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
        [ProducesResponseType(typeof(FootOptionViewModelAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] BaseParameters parameters)
        {
            var coreFootOptionsAndPages = await _footOptionService.GetAllAsync(parameters);

            var apiFootOptions = new List<FootOptionViewModel>();

            for (int i = 0; i < coreFootOptionsAndPages.Item1.Count; i++)
            {
                apiFootOptions.Add(APIMapper.MapFootOption(coreFootOptionsAndPages.Item1[i]));
            }

            return Ok(new FootOptionViewModelAndPages(apiFootOptions, coreFootOptionsAndPages.Item2));
        }

        [HttpGet("Active")]
        [ProducesResponseType(typeof(FootOptionViewModelAndPages), 200)]
        public Task<ActionResult> GetAllActiveAsync([FromQuery] BaseParameters parameters)
        {
            parameters.IsActive = true;

            return GetAllAsync(parameters);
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
