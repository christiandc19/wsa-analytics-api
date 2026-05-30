using System.ComponentModel.DataAnnotations;

namespace wsa_analytics_api.Models
{
    /// <summary>
    /// Stores a visitor session.
    /// One visitor can generate many events.
    /// Example:
    /// Home Page View
    /// Chat Opened
    /// Survey Started
    /// </summary>
    public class AnalyticsSession
    {
        // Primary Key
        [Key]
        public int Id { get; set; }

        // Community identifier
        // Example:
        // robin-run
        // asbury-heights
        public string ClientKey { get; set; } = string.Empty;

        // Unique browser session id
        // Example:
        // 7f8a9c3e-1234-5678
        public string SessionId { get; set; } = string.Empty;

        // First page visit timestamp
        public DateTime FirstVisit { get; set; }

        // Last activity timestamp
        public DateTime LastVisit { get; set; }

        // Traffic source
        // Example:
        // Google
        // Bing
        // Facebook
        // Direct
        public string? Referrer { get; set; }

        // Device category
        // Example:
        // Desktop
        // Mobile
        // Tablet
        public string? DeviceType { get; set; }

        // Browser name
        // Example:
        // Chrome
        // Safari
        // Edge
        public string? Browser { get; set; }
    }
}