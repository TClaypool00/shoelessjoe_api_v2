using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShoelessJoeAPI.App.APIModels;
using ShoelessJoeAPI.App.App_Code;
using ShoelessJoeAPI.App.App_Code.AuthorizationAttributres;
using ShoelessJoeAPI.Core.IServices;
using ShoelessJoeAPI.Core.Parameters;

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
        public async Task<ActionResult> GetAllAsync([FromQuery] ActivityPameters pameters)
        {
            var coreActivities = await _activityService.GetAllActivitiesAsync(pameters);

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
