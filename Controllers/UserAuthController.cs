using gestionAutenticacion.Model;
using gestionAutenticacion.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace gestionAutenticacion.Controllers;
[ApiController]
[Route("api/[controller]")]
public class UserAuthController : ControllerBase
{
    private readonly UserAuthService _userAuthService;

    public UserAuthController(UserAuthService userAuthService)
    {
        this._userAuthService = userAuthService;
    }

    [Authorize(Roles = "ADMIN")]
    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserCreateRequestDTO user)
    {
        if (user == null)
        {
            return BadRequest("The request body is empty");
        }
        
        var userCreated = await _userAuthService.CreateUser(user);
        return CreatedAtAction(nameof(CreateUser), new { userCreated },userCreated);
    }
    
    [Authorize]
    [HttpGet("{email}")]
    public async Task<IActionResult> GetByEmail(string email)
    {
        var user = await _userAuthService.getByEmail(email);
        return Ok(user);
    }
    
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] UserLoginRequestDTO user)
    {
        if (user == null)
        {
            return BadRequest("The request body is empty");
        }
        var token =  await _userAuthService.login(user);
        return Ok(new
        {
            AccesToken = token,
            Type = "Baerer"
        });
    }
}