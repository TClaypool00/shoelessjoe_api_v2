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
    public class ModelsController(IModelService modelService) : ControllerHelper
    {
        #region Private Fields
        private readonly IModelService _modelService = modelService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(ModelViewModelsAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] ModelParameters parameters)
        {
            var coreModelsAndPages = await _modelService.GetAllAsync(parameters);
            var modelViewModel = new List<ModelViewModel>();

            for (int i = 0; i < coreModelsAndPages.Item1.Count; i++)
            {
                modelViewModel.Add(APIMapper.MapModel(coreModelsAndPages.Item1[i]));
            }

            return Ok(new ModelViewModelsAndPages(modelViewModel, coreModelsAndPages.Item2));
        }

        [HttpGet("Active")]
        [ProducesResponseType(typeof(ModelViewModelsAndPages), 200)]
        public Task<ActionResult> GetAllActiveAsync([FromQuery] ModelParameters parameters)
        {
            parameters.IsActive = true;

            return GetAllAsync(parameters);
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(ModelViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id, [FromQuery] bool? includeDropDowns = null)
        {
            var coreModel = await _modelService.GetByIdAsync(id, includeDropDowns);

            var modelViewModel = APIMapper.MapModel(coreModel);

            return Ok(modelViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(ModelViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] ModelViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreModel = APIMapper.MapModel(model);

            coreModel = await _modelService.CreateAsync(coreModel);

            var modelViewModel = APIMapper.MapModel(coreModel);

            return Ok(modelViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ModelViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] ModelViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            model.ModelId = id;

            var coreModel = APIMapper.MapModel(model);

            coreModel = await _modelService.UpdateAsync(coreModel);

            var modelViewModel = APIMapper.MapModel(coreModel);

            return Ok(modelViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _modelService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
