using wsa_analytics_api.Data;
using wsa_analytics_api.DTOs;
using wsa_analytics_api.Models;

namespace wsa_analytics_api.Services
{
    /// <summary>
    /// Handles analytics business logic.
    /// 
    /// Controllers should call this service instead
    /// of directly talking to the database.
    /// </summary>
    public class AnalyticsService : IAnalyticsService
    {
        private readonly AnalyticsDbContext _db;

        /// <summary>
        /// Constructor
        /// Injects AnalyticsDbContext
        /// </summary>
        public AnalyticsService(
            AnalyticsDbContext db)
        {
            _db = db;
        }

        /// <summary>
        /// Saves an analytics event.
        /// 
        /// Later we will also:
        /// - Create sessions
        /// - Update sessions
        /// - Calculate metrics
        /// </summary>
        public async Task<int> TrackEventAsync(
            TrackEventRequest request)
        {
            var analyticsEvent = new AnalyticsEvent
            {
                ClientKey = request.ClientKey,
                SessionId = request.SessionId,
                EventType = request.EventType,
                PageUrl = request.PageUrl,
                CreatedAt = DateTime.UtcNow
            };

            _db.AnalyticsEvents.Add(analyticsEvent);

            await _db.SaveChangesAsync();

            return analyticsEvent.Id;
        }
    }
}