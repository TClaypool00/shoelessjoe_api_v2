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
    public class ManufacturersController(IManufacturerService manufacturerService) : ControllerHelper
    {
        #region Private Fields
        private readonly IManufacturerService _manufacturerService = manufacturerService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(ManufacturerViewModelsAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] BaseParameters parameters)
        {
            var coreManufacturersAndPages = await _manufacturerService.GetAllAsync(parameters);
            var manufacturerViewModels = new List<ManufacturerViewModel>();

            for (int i = 0; i < coreManufacturersAndPages.Item1.Count; i++)
            {
                manufacturerViewModels.Add(APIMapper.MapManufacturer(coreManufacturersAndPages.Item1[i]));
            }

            return Ok(new ManufacturerViewModelsAndPages(manufacturerViewModels, coreManufacturersAndPages.Item2));
        }

        [HttpGet("Active")]
        [ProducesResponseType(typeof(ManufacturerViewModelsAndPages), 200)]
        public Task<ActionResult> GetAllActiveAsync([FromQuery] BaseParameters parameters)
        {
            parameters.IsActive = true;

            return GetAllAsync(parameters);
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(ManufacturerViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var coreManufacturer = await _manufacturerService.GetByIdAsync(id);

            var manufacturerViewModel = APIMapper.MapManufacturer(coreManufacturer);

            return Ok(manufacturerViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(ManufacturerViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] ManufacturerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreManufacturer = APIMapper.MapManufacturer(model);

            coreManufacturer = await _manufacturerService.CreateAsync(coreManufacturer);

            var manufacturerViewModel = APIMapper.MapManufacturer(coreManufacturer);

            return Ok(manufacturerViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ManufacturerViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] ManufacturerViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            model.ManufacturerId = id;

            var coreManufacturer = APIMapper.MapManufacturer(model);

            coreManufacturer = await _manufacturerService.UpdateAsync(coreManufacturer);

            var manufacturerViewModel = APIMapper.MapManufacturer(coreManufacturer);

            return Ok(manufacturerViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _manufacturerService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
