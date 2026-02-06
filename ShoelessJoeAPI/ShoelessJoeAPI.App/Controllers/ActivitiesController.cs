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
    [CheckIfTokenHasBeenBlacklisted]
    public class ActivitiesController(IActivityService activityService) : Controller
    {
        #region Private Fields
        private readonly IActivityService _activityService = activityService;
        #endregion

        #region Public Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<ActivityViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, int? userId = null, int? roleId = null)
        {
            var coreActivities = await _activityService.GetAllActivitiesAsync(index, search, userId, roleId);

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
