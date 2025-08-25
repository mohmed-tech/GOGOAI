using FixoraBackend.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System;
using FixoraBackend.Services;
using Microsoft.EntityFrameworkCore;
using FixoraBackend.Models;
using FixoraBackend.DTOs.FixoraBackend.DTOs;

namespace FixoraBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LocationController : ControllerBase
    {
        private readonly MainDbContext _context;
        private readonly LocationHistoryService _locationHistoryService;

        public LocationController(MainDbContext context, LocationHistoryService locationHistoryService)
        {
            _context = context;
            _locationHistoryService = locationHistoryService;
        }

        [Authorize(Roles = "Client,Provider")]
        [HttpPost("update")]
        public async Task<IActionResult> UpdateLocation(UpdateLocationRequest request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return NotFound(new { message = "User not found" });

            await _locationHistoryService.SaveProviderLocationAsync(user.Id, request.Latitude, request.Longitude, null);

            user.Latitude = request.Latitude;
            user.Longitude = request.Longitude;
            user.LastLocationUpdate = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Location updated successfully" });
        }
    }
}




