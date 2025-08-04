using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace testingApikey.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApikeyController : ControllerBase
    {
        private readonly IApiKeyRotationService _apiKeyRotationService;

        public ApikeyController(IApiKeyRotationService apiKeyRotationService)
        {
            _apiKeyRotationService = apiKeyRotationService;
        }

       
        [HttpGet("current")]
        public IActionResult GetCurrentApiKey()
        {
            try
            {
                var currentApiKey = _apiKeyRotationService.GetCurrentApiKey();
                return Ok(new { ApiKey = currentApiKey });
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error fetching API key: {ex.Message}");
            }
        }

    }
}
