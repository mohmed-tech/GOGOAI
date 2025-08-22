using FixoraBackend.Models;
using FixoraBackend.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly SupervisorService _supervisorService;

    public AuthController(AuthService authService, SupervisorService supervisorService)
    {
        _authService = authService;
        _supervisorService = supervisorService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        var token = await _authService.LoginAsync(request);
        return Ok(new { token });
    }

    [HttpPost("change-provider-supervisor")]
    public async Task<IActionResult> ChangeProviderSupervisor(int providerId, int newSupervisorId)
    {
        var success = await _supervisorService.ChangeProviderSupervisorAsync(providerId, newSupervisorId, "Admin");

        if (!success)
            return BadRequest(new { message = "Failed to change supervisor" });

        return Ok(new { message = "Supervisor changed successfully" });
    }
}









