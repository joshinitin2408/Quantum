using Microsoft.AspNetCore.Mvc;
using Quantum.API.DbContext.Table;
using Quantum.API.Service.I;
using Microsoft.Extensions.Logging;

namespace Quantum.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SubscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly ILogger<SubscriptionController> _logger;

        public SubscriptionController(ISubscriptionService subscriptionService, ILogger<SubscriptionController> logger)
        {
            _subscriptionService = subscriptionService;
            _logger = logger;
        }

        [HttpGet("GetSubscriptionDetails")]
        public async Task<IActionResult> GetSubscriptionDetails(DateTime? endDate)
        {
            try
            {
                // Fetch subscription details
                var subscriptionDetails = await _subscriptionService.GetSubscriptionDetails(endDate);

                // Check if the subscription details are null
                if (subscriptionDetails == null)
                {
                    _logger.LogWarning("No subscription details found for the user.");
                    return NotFound(new { Message = "No subscription details found." });
                }

                // Log successful retrieval
                _logger.LogInformation("Successfully retrieved subscription details for User ID: {UserId}", subscriptionDetails);

                // Return subscription details
                return Ok(subscriptionDetails);
            }
            catch (Exception ex)
            {
                // Log the exception
                _logger.LogError(ex, "Error processing subscription request.");

                // Return error response
                return StatusCode(500, new
                {
                    Error = "Internal Server Error",
                    Details = ex.Message
                });
            }
        }
    }
}
