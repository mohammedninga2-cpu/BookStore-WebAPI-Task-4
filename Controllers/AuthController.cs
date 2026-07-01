using BookStoreAPI.Helpers;
using BookStoreAPI.DTOs;
using BookStoreAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;

    private readonly JwtService _jwtService;

public AuthController(
    UserManager<ApplicationUser> userManager,
    JwtService jwtService)
{
    _userManager = userManager;
    _jwtService = jwtService;
}
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<IActionResult> Register(RegisterDto model)
    {
        var user = new ApplicationUser
        {
            FullName = model.FullName,
            UserName = model.Email,
            Email = model.Email
        };

        var result = await _userManager.CreateAsync(user, model.Password);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "User");

        if (!roleResult.Succeeded)
        {
            return BadRequest(roleResult.Errors);
        }

        return Ok("User Registered Successfully");


    }
[HttpPost("login")]
[AllowAnonymous]
public async Task<IActionResult> Login(LoginDto model)
{
    var user = await _userManager.FindByEmailAsync(model.Email);

    if (user == null)
        return Unauthorized("Invalid Email or Password");

    bool validPassword =
        await _userManager.CheckPasswordAsync(user, model.Password);

    if (!validPassword)
        return Unauthorized("Invalid Email or Password");

    var roles = await _userManager.GetRolesAsync(user);
    var token = _jwtService.CreateToken(user, roles);

    return Ok(new
    {
        Token = token
    });
}

    
}
