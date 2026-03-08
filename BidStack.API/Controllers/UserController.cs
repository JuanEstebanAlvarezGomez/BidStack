using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using BidStack.API.DTOs.Request;
using BidStack.API.DTOs.Response;
using BidStack.Domain.Entities;
using BidStack.Domain.Interfaces.Services;

namespace BidStack.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly ILogger<UserController> _logger;

    public UserController(
        IUserService userService,
        IMapper mapper,
        ILogger<UserController> logger)
    {
        _userService = userService;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDTO>>> GetAll()
    {
        var users = await _userService.GetAllAsync();
        var userDto = _mapper.Map<IEnumerable<UserResponseDTO>>(users);
        return Ok(userDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDTO>> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user == null)
            return NotFound(new { message = $"Usuario con ID {id} no encontrado" });

        var userDto = _mapper.Map<UserResponseDTO>(user);
        return Ok(userDto);
    }

    [HttpPost]
    public async Task<ActionResult<UserResponseDTO>> Create(UserRequestDTO dto)
    {
        try
        {
            var user = _mapper.Map<User>(dto);
            var createdUser = await _userService.CreateAsync(user);
            var responseDto = _mapper.Map<UserResponseDTO>(createdUser);

            return CreatedAtAction(
                nameof(GetById),
                new { id = responseDto.Id },
                responseDto);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UserRequestDTO dto)
    {
        try
        {
            var user = _mapper.Map<User>(dto);
            await _userService.UpdateAsync(id, user);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _userService.DeleteAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

}

