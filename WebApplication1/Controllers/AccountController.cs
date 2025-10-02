using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApplication1.DTO;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _config;

        public AccountController(UserManager<ApplicationUser> userManager ,IConfiguration config)
        {
            _userManager= userManager;
            _config= config;
        }
        [HttpPost("Register")] //api/Account/Register
        public async Task<IActionResult> Register(RegisterDTO userDto)
        {
            //3 steps: Mapping , save to database ,check IdentityResult
            ApplicationUser user = new ApplicationUser();
            user.UserName = userDto.Name;
            user.Email = userDto.Email;
            IdentityResult result= await _userManager.CreateAsync(user, userDto.Password);
            if (result.Succeeded) {
                await _userManager.AddToRoleAsync(user, "User");
                return Created("api/Account/Login","Created Successfully");
            }
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("error", error.Description);
            }
            return BadRequest(ModelState);
        }

        [HttpPost("Login")] //api/Account/Login
        public async Task <IActionResult> Login(LoginDTO loggedUser)
        {
            ApplicationUser userFromDB= await _userManager.FindByEmailAsync(loggedUser.email);
            if (userFromDB != null) {
                bool exist = await _userManager.CheckPasswordAsync(userFromDB, loggedUser.password);
                if (exist)
                {
                   var token= await GenerateJwtToken(userFromDB);
                    return Ok(new { Token = token });
                }
            }
            return Unauthorized("Invalid credentials");

        }

        private async Task<string> GenerateJwtToken(ApplicationUser user)
        {
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString())
        };

            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires:
                   DateTime.Now.AddMinutes(Convert.ToDouble(_config["Jwt:ExpireMinutes"])),
                signingCredentials: creds

            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}

