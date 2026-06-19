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
    public class PurchaseMessagesController(IPurchaseMesssageService purchaseMesssageService) : ControllerHelper
    {
        #region Private Fields
        private readonly IPurchaseMesssageService _purchaseMesssageService = purchaseMesssageService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(PurchaseMessageViewModelAndPages), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] PurchaseMessageParameters parameters)
        {
            var corePurchaseMessagesAndPages = await _purchaseMesssageService.GetAllAsync(parameters);
            var purchaseMessagesViewModels = new List<PurchaseMessageViewModel>();

            for (int i = 0; i < corePurchaseMessagesAndPages.Item1.Count; i++)
            {
                purchaseMessagesViewModels.Add(APIMapper.MapPurchaseMessage(corePurchaseMessagesAndPages.Item1[i]));
            }

            return Ok(new PurchaseMessageViewModelAndPages(purchaseMessagesViewModels, corePurchaseMessagesAndPages.Item2));
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(PurchaseMessageViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var corePurchaseMessage = await _purchaseMesssageService.GetByIdAsync(id);

            var purchaseMessageViewModel = APIMapper.MapPurchaseMessage(corePurchaseMessage);

            return Ok(purchaseMessageViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(PurchaseMessageViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromForm] PurchaseMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreModel = await APIMapper.MapPurchaseMessage(model);

            coreModel = await _purchaseMesssageService.CreateAsync(coreModel);

            var modelViewModel = APIMapper.MapPurchaseMessage(coreModel);

            return Ok(modelViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(PurchaseMessageViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromBody] PurchaseMessageViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            model.PurchaseMessageId = id;

            var coreModel = await APIMapper.MapPurchaseMessage(model);

            coreModel = await _purchaseMesssageService.UpdateAsync(coreModel);

            var modelViewModel = APIMapper.MapPurchaseMessage(coreModel);

            return Ok(modelViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _purchaseMesssageService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
