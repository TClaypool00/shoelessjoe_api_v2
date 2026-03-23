using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.App_Code;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.App.Controllers.Helpers;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.DataAccess.Services;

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
    public class ShoeCollectionsController(IShoeCollectionService shoeService) : ControllerHelper
    {
        #region Private Fields
        private readonly IShoeCollectionService _shoeCollectionService = shoeService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<ShoeCollectionViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, bool? isActive = null, int? modelId = null, int? userId = null, DateTime? dateCreated = null)
        {
            var coreShoeCollections = await _shoeCollectionService.GetAllAsync(index, search, isActive, dateCreated, modelId, userId);
            var shoeCollectionViewModels = new List<ShoeCollectionViewModel>();

            for (int i = 0; i < coreShoeCollections.Count; i++)
            {
                shoeCollectionViewModels.Add(APIMapper.MapShoeCollection(coreShoeCollections[i]));
            }

            return Ok(shoeCollectionViewModels);
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(ShoeCollectionViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id, [FromQuery] bool? includeDropDowns = null)
        {
            var coreShoeCollections = await _shoeCollectionService.GetByIdAsync(id, includeDropDowns);

            var shoeCollectionsViewModel = APIMapper.MapShoeCollection(coreShoeCollections);

            return Ok(shoeCollectionsViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(ShoeViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromForm] ShoeCollectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreShoeCollection = await APIMapper.MapShoeCollection(model);

            coreShoeCollection = await _shoeCollectionService.CreateAsync(coreShoeCollection);

            var createdShoeCollectionViewModel = APIMapper.MapShoeCollection(coreShoeCollection);

            return Ok(createdShoeCollectionViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ShoeViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromForm] ShoeCollectionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            model.ShoeCollectionId = id;

            var coreShoeCollection = await APIMapper.MapShoeCollection(model);

            coreShoeCollection = await _shoeCollectionService.UpdateAsync(coreShoeCollection);

            var mappedShoeCollectionViewModel = APIMapper.MapShoeCollection(coreShoeCollection);

            return Ok(mappedShoeCollectionViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _shoeCollectionService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
