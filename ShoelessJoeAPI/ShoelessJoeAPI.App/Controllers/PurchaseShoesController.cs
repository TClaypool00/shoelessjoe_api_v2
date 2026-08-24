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
    public sealed class PurchaseShoesController(IPurchaseShoeService purchaseShoeService) : ControllerHelper
    {
        #region Private Fields
        private readonly IPurchaseShoeService _purchaseShoeService = purchaseShoeService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(PurchaseShoeViewModelsAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] PurchaseShoeParameters parameters)
        {
            var corePurchaseShoesAndPages = await _purchaseShoeService.GetAllAsync(parameters);
            var pruchaseShoesViewModels = new List<PurchaseShoeViewModel>();

            for (int i = 0; i < corePurchaseShoesAndPages.Item1.Count; i++)
            {
                pruchaseShoesViewModels.Add(APIMapper.MapPurchaseShoe(corePurchaseShoesAndPages.Item1[i]));
            }

            return Ok(new PurchaseShoeViewModelsAndPages(pruchaseShoesViewModels, corePurchaseShoesAndPages.Item2));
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

        [HttpPut("{id}/InPurchase")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<ActionResult> UpdateInPurchaseAsync(int id, [FromBody] InPurchaseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            string result = await _purchaseShoeService.UpdateInPurchaseAsync(id, model.InPurchase);

            return Ok(result);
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
