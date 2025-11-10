using BusinessLogic.Interface;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace OneView_API
{
    [Route("fileserver/files")]
    [ApiController]
    public class FileServerController : ControllerBase
    {

        private readonly IFileServerService _fileServerSerice;

        public FileServerController(IFileServerService fileServerSerice)
        {
            _fileServerSerice = fileServerSerice;
        }

        [HttpGet("{cusomterId}")]
        public async Task<ActionResult<List<string>>> GetFilesByCustomerIdAsync(string cusomterId)
        {
            try
            {
                var files = await _fileServerSerice.GetFilesByCustomerIdAsync(cusomterId);
                return Ok(files);
            }
            catch (Exception)
            {
                return StatusCode(500, "Error fetching files.");
            }
        }








    }
}