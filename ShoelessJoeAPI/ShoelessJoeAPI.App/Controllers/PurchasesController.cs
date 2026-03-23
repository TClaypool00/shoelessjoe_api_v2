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
    public class PurchasesController(IPurchaseService purchaseService) : ControllerHelper
    {
        #region Private Fields
        private readonly IPurchaseService _purchaseService = purchaseService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<PurchaseViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, bool? isActive = null, int? buyerId = null, int? sellerId = null, DateTime? dateCreated = null, DateTime? datePurchased = null, bool? purchased = null)
        {
            var corePurchases = await _purchaseService.GetAllAsync(index, search, isActive, dateCreated, datePurchased, purchased, buyerId, sellerId);
            var pruchaseViewModels = new List<PurchaseViewModel>();

            for (int i = 0; i < corePurchases.Count; i++)
            {
                pruchaseViewModels.Add(APIMapper.MapPurchase(corePurchases[i]));
            }

            return Ok(pruchaseViewModels);
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(PurchaseViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var corePurchase = await _purchaseService.GetByIdAsync(id);

            var purchaseViewModel = APIMapper.MapPurchase(corePurchase);

            return Ok(purchaseViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(PurchaseViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] PurchaseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var corePurchase = APIMapper.MapPurchase(model);

            corePurchase = await _purchaseService.CreateAsync(corePurchase);

            var purchaseViewModel = APIMapper.MapPurchase(corePurchase);

            return Ok(purchaseViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(PurchaseViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] PurchaseViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }
            model.PurchaseId = id;

            var corePurchase = APIMapper.MapPurchase(model);

            corePurchase = await _purchaseService.UpdateAsync(corePurchase);

            var purchaseViewModel = APIMapper.MapPurchase(corePurchase);

            return Ok(purchaseViewModel);
        }

        [HttpPut("Sell/{id}")]
        [ProducesResponseType(typeof(string), 200)]
        public async Task<ActionResult> SellAsync(int id)
        {
            string message = await _purchaseService.SoldAsync(id);

            return Ok(message);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _purchaseService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
