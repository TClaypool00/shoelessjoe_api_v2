using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.App_Code;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.Core.IServices;

namespace ShoelessJoeAPI.App.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [UserIsValid]
    [ProducesResponseType(typeof(string), 400)]
    [ProducesResponseType(typeof(string), 401)]
    [ProducesResponseType(typeof(string), 404)]
    [ProducesResponseType(typeof(string), 500)]
    public class ActivitiesController(IActivityService activityService) : Controller
    {
        #region Private Fields
        private readonly IActivityService _activityService = activityService;
        #endregion

        #region Public Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<ActivityViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, int? roleId = null, int? shoeCollectionId = null, int? shoeId = null, int? footOptionId = null, int? modelId = null, int? manufacturerId = null, int? purchaseId = null, int? purchaseShoeId = null, int? purchaseMessageId = null, int? fileId = null, DateTime? createdAt = null, int? userId = null)
        {
            var coreActivities = await _activityService.GetAllActivitiesAsync(index, search, roleId, shoeCollectionId, shoeId, footOptionId, modelId, manufacturerId, purchaseId, purchaseShoeId, purchaseMessageId, fileId, createdAt, userId);

            var activityViewModels = new List<ActivityViewModel>();

            for (int i = 0; i < coreActivities.Count; i++)
            {
                activityViewModels.Add(APIMapper.MapActivity(coreActivities[i]));
            }

            return Ok(activityViewModels);
        }
        #endregion
    }
}
