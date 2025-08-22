using System;
using System.Threading.Tasks;
using FixoraBackend.Models;
using Microsoft.EntityFrameworkCore;

namespace FixoraBackend.Services
{
    public class LocationHistoryService
    {
        private readonly MainDbContext _db;

        public LocationHistoryService(MainDbContext db)
        {
            _db = db;
        }

        public async Task SaveProviderLocationAsync(string providerId, double latitude, double longitude, int? orderId = null)
        {
            var history = new ProviderLocationHistory
            {
                ProviderId = providerId,
                Latitude = latitude,
                Longitude = longitude,
                RecordedAt = DateTime.UtcNow,
                OrderId = orderId
            };

            _db.ProviderLocationHistories.Add(history);
            await _db.SaveChangesAsync();
        }
    }
}}