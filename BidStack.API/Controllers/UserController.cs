using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using BidStack.API.DTOs.Request;
using BidStack.API.DTOs.Response;
using BidStack.Domain.Entities;
using BidStack.Domain.Interfaces.Services;

namespace BidStack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TeamController : ControllerBase
{
    private readonly IUserService _teamService;
    private readonly IMapper _mapper;
    private readonly ILogger<TeamController> _logger;

    public TeamController(
        IUserService teamService,
        IMapper mapper,
        ILogger<TeamController> logger)
    {
        _teamService = teamService;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDTO>>> GetAll()
    {
        var teams = await _teamService.GetAllAsync();
        var teamsDto = _mapper.Map<IEnumerable<UserResponseDTO>>(teams);
        return Ok(teamsDto);
    }
}

