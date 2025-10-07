using Auth.Api.Dtos;
using Auth.Api.Services;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Auth.Api.Controllers;

public class UserController : ControllerBase
{
	private readonly UserService _serv;

	public UserController(UserService serv)
	{
		_serv = serv;
	}

	[HttpPost("register")]
	public async Task<IActionResult> RegisterAsync([FromBody] UserCreateDto dto)
	{
		return Ok(await _serv.RegisterAsync(dto));
	}

	[HttpPost("login")]
	public async Task<IActionResult> LoginAsync([FromBody] UserLoginDto dto)
	{
		return Ok(await _serv.LoginAsync(dto));
	}

	[HttpPost("get")]
	[Authorize]
	public async Task<IActionResult> GetAsync()
	{
		return Ok(await _serv.GetAsync());
	}

	[HttpPut("update")]
	[Authorize]
	public async Task<IActionResult> UpdateAsync([FromBody] UserUpdateDto dto)
	{
		return Ok(await _serv.UpdateAsync(dto));
	}

	[HttpPatch("password")]
	[Authorize]
	public async Task<IActionResult> ChangePasswordAsync([FromBody] PasswordChangeDto dto)
	{
		return Ok(await _serv.ChangePasswordAsync(dto));
	}
}
