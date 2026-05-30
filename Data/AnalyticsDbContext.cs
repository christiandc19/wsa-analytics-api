using Microsoft.EntityFrameworkCore;
using wsa_analytics_api.Models;

namespace wsa_analytics_api.Data
{
    /// <summary>
    /// Main database connection for WSA Analytics.
    ///
    /// This tells Entity Framework:
    /// - Which tables exist
    /// - Which models map to those tables
    /// </summary>
    public class AnalyticsDbContext : DbContext
    {
        // Constructor used by Dependency Injection
        public AnalyticsDbContext(
            DbContextOptions<AnalyticsDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// AnalyticsSessions table
        /// </summary>
        public DbSet<AnalyticsSession> AnalyticsSessions { get; set; }

        /// <summary>
        /// AnalyticsEvents table
        /// </summary>
        public DbSet<AnalyticsEvent> AnalyticsEvents { get; set; }
    }
}