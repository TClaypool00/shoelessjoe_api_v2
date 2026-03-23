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
    public class PurchaseShoesController(IPurchaseShoeService purchaseShoeService) : ControllerHelper
    {
        #region Private Fields
        private readonly IPurchaseShoeService _purchaseShoeService = purchaseShoeService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<PurchaseShoeViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, bool? isActive = null, int? userId = null, DateTime? dateCreated = null, int? shoeId = null, int? purchaseId = null)
        {
            var corePurchaseShoes = await _purchaseShoeService.GetAllAsync(index, search, isActive, dateCreated, purchaseId, shoeId, userId);
            var pruchaseShoesViewModels = new List<PurchaseShoeViewModel>();

            for (int i = 0; i < corePurchaseShoes.Count; i++)
            {
                pruchaseShoesViewModels.Add(APIMapper.MapPurchaseShoe(corePurchaseShoes[i]));
            }

            return Ok(pruchaseShoesViewModels);
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(PurchaseShoeViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var corePurchaseShoe = await _purchaseShoeService.GetByIdAsync(id);

            var purchaseShoeViewModel = APIMapper.MapPurchaseShoe(corePurchaseShoe);

            return Ok(purchaseShoeViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(PurchaseShoeViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] PurchaseShoeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var corePurchaseShoe = APIMapper.MapPurchaseShoe(model);

            corePurchaseShoe = await _purchaseShoeService.CreateAsync(corePurchaseShoe);

            var purchaseShoeViewModel = APIMapper.MapPurchaseShoe(corePurchaseShoe);

            return Ok(purchaseShoeViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(PurchaseViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] PurchaseShoeViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }
            model.PurchaseShoeId = id;

            var corePurchaseShoe = APIMapper.MapPurchaseShoe(model);

            corePurchaseShoe = await _purchaseShoeService.UpdateAsync(corePurchaseShoe);

            var purchaseShoeViewModel = APIMapper.MapPurchaseShoe(corePurchaseShoe);

            return Ok(purchaseShoeViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _purchaseShoeService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
