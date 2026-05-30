using wsa_analytics_api.DTOs;

namespace wsa_analytics_api.Services
{
    /// <summary>
    /// Defines what the analytics service can do.
    /// 
    /// The controller will call this service instead of talking
    /// directly to the database.
    /// </summary>
    public interface IAnalyticsService
    {
        /// <summary>
        /// Tracks an analytics event.
        /// 
        /// This will eventually:
        /// - Create or update the visitor session
        /// - Save the analytics event
        /// </summary>
        Task<int> TrackEventAsync(TrackEventRequest request);
    }
}