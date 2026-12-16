using Backend.Services;
using Microsoft.AspNetCore.Mvc;
using Backend.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserProgressController : ControllerBase
{
    private readonly IUserProgressService _progressService;

    public UserProgressController(IUserProgressService progressService)
    {
        _progressService = progressService;
    }

    [HttpGet]
    public async Task<ActionResult<List<HistoryEntryDto>>> GetUserHistory(
        [FromQuery] Guid? userId,
        [FromQuery] HistoryFilterDto filter)
    {
        var history = await _progressService.GetUserHistory(User, userId, filter);
        return Ok(history);
    }
}
