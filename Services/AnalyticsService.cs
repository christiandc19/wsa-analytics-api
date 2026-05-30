using Microsoft.EntityFrameworkCore;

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


        /// Tracks an analytics event.
        ///
        /// Workflow:
        /// 1. Check if session exists
        /// 2. Create session if missing
        /// 3. Update LastVisit if existing
        /// 4. Save analytics event
        /// </summary>
        public async Task<int> TrackEventAsync(
            TrackEventRequest request)
        {
            // ==========================================
            // Look for existing session
            // ==========================================
            var session = await _db.AnalyticsSessions
                .FirstOrDefaultAsync(s =>
                    s.SessionId == request.SessionId &&
                    s.ClientKey == request.ClientKey);

            // ==========================================
            // Session does not exist
            // Create a new session
            // ==========================================
            if (session == null)
            {
                session = new AnalyticsSession
                {
                    ClientKey = request.ClientKey,
                    SessionId = request.SessionId,

                    FirstVisit = DateTime.UtcNow,
                    LastVisit = DateTime.UtcNow,

                    Referrer = request.Referrer,
                    DeviceType = request.DeviceType,
                    Browser = request.Browser
                };

                _db.AnalyticsSessions.Add(session);
            }
            else
            {
                // ==========================================
                // Existing session found
                // Update last activity timestamp
                // ==========================================
                session.LastVisit = DateTime.UtcNow;
            }

            // ==========================================
            // Create analytics event
            // ==========================================
            var analyticsEvent = new AnalyticsEvent
            {
                ClientKey = request.ClientKey,
                SessionId = request.SessionId,
                EventType = request.EventType,
                PageUrl = request.PageUrl,
                CreatedAt = DateTime.UtcNow
            };

            _db.AnalyticsEvents.Add(analyticsEvent);

            // Save everything
            await _db.SaveChangesAsync();

            return analyticsEvent.Id;
        }
            }
        }