using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.APIModels.PagesModels;
using ShoelessJoeAPI.App.App_Code;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.App.Controllers.Helpers;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.Core.Parameters;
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
    public class ShoesController(IShoeService shoeService) : ControllerHelper
    {
        #region Private Fields
        private readonly IShoeService _shoeService = shoeService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(ShoeViewModelsAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] ShoeParameters parameters)
        {
            var coreShoesAndPages = await _shoeService.GetAllAsync(parameters);
            var shoeViewModels = new List<ShoeViewModel>();

            for (int i = 0; i < coreShoesAndPages.Item1.Count; i++)
            {
                shoeViewModels.Add(APIMapper.MapShoe(coreShoesAndPages.Item1[i]));
            }

            return Ok(new ShoeViewModelsAndPages(shoeViewModels, coreShoesAndPages.Item2));
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(ShoeViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id, [FromQuery] bool? includeDropDowns = null)
        {
            var coreShoe = await _shoeService.GetByIdAsync(id, includeDropDowns);

            var shoeViewModel = APIMapper.MapShoe(coreShoe);

            return Ok(shoeViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(ShoeViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] ShoeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreShoe = APIMapper.MapShoe(model);

            coreShoe = await _shoeService.CreateAsync(coreShoe);

            var shoeViewModel = APIMapper.MapShoe(coreShoe);

            return Ok(shoeViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ShoeViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] ShoeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            model.ShoeId = id;

            var coreShoe = APIMapper.MapShoe(model);

            coreShoe = await _shoeService.UpdateAsync(coreShoe);

            var shoeViewModel = APIMapper.MapShoe(coreShoe);

            return Ok(shoeViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _shoeService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
