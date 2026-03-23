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
    public class ShoesController(IShoeService shoeService) : ControllerHelper
    {
        #region Private Fields
        private readonly IShoeService _shoeService = shoeService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<ShoeViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, bool? isActive = null, int? shoeCollectionId = null, int? footOptionId = null, int? userId = null, DateTime? dateCreated = null)
        {
            var coreShoes = await _shoeService.GetAllAsync(index, search, isActive, shoeCollectionId, footOptionId, userId, dateCreated);
            var shoeViewModels = new List<ShoeViewModel>();

            for (int i = 0; i < coreShoes.Count; i++)
            {
                shoeViewModels.Add(APIMapper.MapShoe(coreShoes[i]));
            }

            return Ok(shoeViewModels);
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
