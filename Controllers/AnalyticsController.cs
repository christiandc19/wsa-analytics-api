using Microsoft.AspNetCore.Mvc;
using wsa_analytics_api.DTOs;
using wsa_analytics_api.Services;

namespace wsa_analytics_api.Controllers
{
    /// <summary>
    /// Analytics tracking endpoints.
    /// Receives events from websites and widgets.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;

        // ==========================================
        // Constructor
        // Injects AnalyticsService through its interface
        // ==========================================
        public AnalyticsController(
            IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        /// <summary>
        /// Tracks an analytics event.
        /// Example: page_view, chat_opened, survey_completed
        /// </summary>
        [HttpPost("track")]
        public async Task<IActionResult> TrackEvent(
            [FromBody] TrackEventRequest request)
        {
            var eventId = await _analyticsService.TrackEventAsync(request);

            return Ok(new
            {
                Success = true,
                Message = "Event saved successfully",
                EventId = eventId
            });
        }
    }
}