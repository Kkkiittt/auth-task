using System.ComponentModel.DataAnnotations;

using Auth.Api.Dtos;
using Auth.Api.Exceptions;
using Auth.Data;

using static BCrypt.Net.BCrypt;

using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;

namespace Auth.Api.Services;

public class UserService
{
	private readonly AppDbContext _db;
	private readonly IConfiguration _conf;
	private readonly IHttpContextAccessor _acc;

	public UserService(AppDbContext db, IConfiguration conf, IHttpContextAccessor acc)
	{
		_db = db;
		_conf = conf;
		_acc = acc;
	}

	public async Task<bool> RegisterAsync(UserCreateDto dto)
	{
		if(await _db.Users.AnyAsync(u => u.Email == dto.Email) || await _db.Users.AnyAsync(u => u.Username == dto.Username))
			throw new TakenException("Email");

		if(dto.Password.Length < 6 || dto.Password.Length > 32 || dto.Password.All(ch => char.IsLetterOrDigit(ch)))
			throw new ValidationException("Password must be between 6 and 32 characters, and contain special character");

		var user = dto.ToUser();

		_db.Users.Add(user);
		return await _db.SaveChangesAsync() > 0;
	}

	public async Task<string> LoginAsync(UserLoginDto dto)
	{
		User user = await _db.Users.FirstOrDefaultAsync(u => u.Email == dto.Email) ?? throw new UnauthorizedAccessException("Invalid credentials");

		if(!Verify(dto.Password, user.Password))
			throw new UnauthorizedAccessException("Invalid credentials");

		return CreateToken(user);
	}

	public async Task<UserGetDto> GetAsync()
	{
		int id = GetId();

		return new UserGetDto(await _db.Users.FirstOrDefaultAsync(u => u.Id == id) ?? throw new NotFoundException("User"));
	}

	public async Task<bool> UpdateAsync(UserUpdateDto dto)
	{
		int id = GetId();
		User user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id) ?? throw new NotFoundException("User");

		if(await _db.Users.AnyAsync(u => u.Email == dto.Email && u.Id != id) || await _db.Users.AnyAsync(u => u.Username == dto.Username && u.Id != id))
			throw new TakenException("Email or Username");

		dto.SetUser(user);
		_db.Users.Update(user);
		return await _db.SaveChangesAsync() > 0;
	}

	public async Task<bool> ChangePasswordAsync(PasswordChangeDto dto)
	{
		int id = GetId();
		User user = await _db.Users.FirstOrDefaultAsync(u => u.Id == id) ?? throw new NotFoundException("User");

		if(!Verify(dto.OldPassword, user.Password))
			throw new UnauthorizedAccessException("Invalid credentials");

		if(dto.NewPassword.Length < 6 || dto.NewPassword.Length > 32 || dto.NewPassword.All(ch => char.IsLetterOrDigit(ch)))
			throw new ValidationException("Password must be between 6 and 32 characters, and contain special character");

		user.Password = HashPassword(dto.NewPassword);
		_db.Users.Update(user);
		return await _db.SaveChangesAsync() > 0;
	}

	private int GetId()
	{
		return int.Parse(_acc.HttpContext.User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier).Value);
	}

	private string CreateToken(User user)
	{
		Claim[] claims = new[]
		{
			new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
			new Claim(ClaimTypes.Name, user.Username),
			new Claim(ClaimTypes.Email, user.Email)
		};

		var key = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(_conf["Jwt:Key"]));

		var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

		JwtSecurityToken token = new JwtSecurityToken(
					claims: claims,
					expires: DateTime.Now.AddMinutes(15),
					signingCredentials: creds,
					issuer: _conf["Jwt:Issuer"],
					audience: _conf["Jwt:Audience"]
				);
		return new JwtSecurityTokenHandler().WriteToken(token);
	}
}
