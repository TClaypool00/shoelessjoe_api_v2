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
    public class ShoeCollectionsController(IShoeCollectionService shoeService) : ControllerHelper
    {
        #region Private Fields
        private readonly IShoeCollectionService _shoeCollectionService = shoeService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(ShoeCollectionViewModelsAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] ShoeCollectionParameters parameters)
        {
            var coreShoeCollectionsAndPages = await _shoeCollectionService.GetAllAsync(parameters);
            var shoeCollectionViewModels = new List<ShoeCollectionViewModel>();

            for (int i = 0; i < coreShoeCollectionsAndPages.Item1.Count; i++)
            {
                shoeCollectionViewModels.Add(APIMapper.MapShoeCollection(coreShoeCollectionsAndPages.Item1[i]));
            }

            return Ok(new ShoeCollectionViewModelsAndPages(shoeCollectionViewModels, coreShoeCollectionsAndPages.Item2));
        }

        [HttpGet("ForSale")]
        [ProducesResponseType(typeof(ShoeCollectionViewModelsAndPages), 200)]
        public async Task<ActionResult> GetForSaleShoeCollectionsAsync([FromQuery] ForSellShoeParameters parameters)
        {
            var coreShoeCollectionsAndPages = await _shoeCollectionService.GetForSaleShoeCollectionsAsync(parameters);
            var shoeCollectionViewModels = new List<ShoeCollectionViewModel>();
            for (int i = 0; i < coreShoeCollectionsAndPages.Item1.Count; i++)
            {
                shoeCollectionViewModels.Add(APIMapper.MapShoeCollection(coreShoeCollectionsAndPages.Item1[i]));
            }
            return Ok(new ShoeCollectionViewModelsAndPages(shoeCollectionViewModels, coreShoeCollectionsAndPages.Item2));
        }

        [HttpGet("{id}")]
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
        [ProducesResponseType(typeof(ShoeCollectionViewModel), 200)]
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
        [ProducesResponseType(typeof(ShoeCollectionViewModel), 200)]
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
