using System.ComponentModel.DataAnnotations;

namespace wsa_analytics_api.Models
{
    /// <summary>
    /// Stores individual analytics events.
    /// Examples:
    /// - page_view
    /// - chat_opened
    /// - survey_started
    /// - survey_completed
    /// </summary>
    public class AnalyticsEvent
    {
        // Primary Key
        [Key]
        public int Id { get; set; }

        // Community identifier
        // Example:
        // robin-run
        // asbury-heights
        public string ClientKey { get; set; } = string.Empty;

        // Links this event to a session
        // Example:
        // abc123
        public string SessionId { get; set; } = string.Empty;

        // Event type
        // Examples:
        // page_view
        // chat_opened
        // chat_started
        // lead_created
        // survey_started
        // survey_completed
        // webform_submitted
        // tour_requested
        public string EventType { get; set; } = string.Empty;

        // Page where the event occurred
        // Example:
        // https://robinrun.com
        // https://robinrun.com/floorplans
        public string? PageUrl { get; set; }

        // Timestamp of the event
        public DateTime CreatedAt { get; set; }
    }
}