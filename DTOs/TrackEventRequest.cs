namespace wsa_analytics_api.DTOs
{
    /// <summary>
    /// Incoming analytics event request.
    ///
    /// This DTO is sent by:
    /// - Website tracking script
    /// - Chatbot widget
    /// - Survey widget
    /// - Webform widget
    /// </summary>
    public class TrackEventRequest
    {
        // Community identifier
        // Example:
        // robin-run
        public string ClientKey { get; set; } = string.Empty;

        // Browser session identifier
        public string SessionId { get; set; } = string.Empty;

        // Event type
        // Example:
        // page_view
        // chat_opened
        // survey_completed
        public string EventType { get; set; } = string.Empty;

        // Page URL where the event occurred
        public string? PageUrl { get; set; }

        // Referrer source
        public string? Referrer { get; set; }

        // Desktop / Mobile / Tablet
        public string? DeviceType { get; set; }

        // Chrome / Edge / Safari
        public string? Browser { get; set; }
    }
}