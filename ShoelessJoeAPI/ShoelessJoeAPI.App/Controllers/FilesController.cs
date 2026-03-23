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
    public class FilesController(IFileService fileService) : ControllerHelper
    {
        #region Private Fields
        private readonly IFileService _fileService = fileService;
        #endregion

        #region Public Methods
        #region GET Methods
        [HttpGet]
        [ProducesResponseType(typeof(List<FileViewModel>), 200)]
        public async Task<ActionResult> GetAllAsync([FromQuery] int? index = null, string search = null, bool? isActive = null, int? shoeCollectionId = null, DateTime? dateCreated = null, bool? isPrimaryPicture = null, int? purchaseMessageId = null)
        {
            var coreFiles = await _fileService.GetAllAsync(index, search, isActive, dateCreated, isPrimaryPicture, shoeCollectionId, purchaseMessageId);
            var fileViewModel = new List<FileViewModel>();

            for (int i = 0; i < coreFiles.Count; i++)
            {
                fileViewModel.Add(APIMapper.MapFile(coreFiles[i]));
            }

            return Ok(fileViewModel);
        }

        [HttpGet("{id}")]
        [AdminAtrribute]
        [ProducesResponseType(typeof(FileViewModel), 200)]
        public async Task<ActionResult> GetByIdAsync(int id)
        {
            var coreFile = await _fileService.GetByIdAsync(id);

            var fileViewModel = APIMapper.MapFile(coreFile);

            return Ok(fileViewModel);
        }
        #endregion

        #region POST Methods
        [HttpPost]
        [ProducesResponseType(typeof(FileViewModel), 200)]
        public async Task<ActionResult> CreateAsync([FromForm] FileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }

            var coreFile = await APIMapper.MapFile(model);

            coreFile = await _fileService.CreateAsync(coreFile);

            var fileViewModel = APIMapper.MapFile(coreFile);

            return Ok(fileViewModel);
        }
        #endregion

        #region PUT Methods
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(ModelViewModel), 200)]
        public async Task<ActionResult> UpdateAsync(int id, [FromForm] FileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(GetErrors());
            }
            model.FileId = id;

            var coreFile = await APIMapper.MapFile(model);

            coreFile = await _fileService.UpdateAsync(coreFile);

            var fileViewModel = APIMapper.MapFile(coreFile);

            return Ok(fileViewModel);
        }
        #endregion

        #region DELETE Methods
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAsync(int id)
        {
            string message = await _fileService.DeleteAsync(id);

            return Ok(message);
        }
        #endregion
        #endregion
    }
}
