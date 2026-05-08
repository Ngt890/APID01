using APID01.DTOS.Account;
using APID01.DTOS.AccountRoles;
using APID01.Model;
using APID01.Repo;
using APID01.ServiceToken;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace APID01.Controllers.Securitty
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        public readonly UserManager<ApplicationUser> _userManager;
        public readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IRefreshTokenRepo _refreshRepo;

        public AuthController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager,IRefreshTokenRepo repo)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _refreshRepo = repo;
        }   



        [HttpPost("register-student")]
        public async Task<IActionResult> RegisterStudent(RegisterDtoRole register)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existingUser = await _userManager.FindByNameAsync(register.UserName);

            if (existingUser != null)
            {
                return BadRequest(new
                {
                    message = "Username already exists."
                });
            }
         
            ApplicationUser user = new ApplicationUser
            {
                UserName = register.UserName,
                Address = register.Address

            };
    
            IdentityResult result = await _userManager.CreateAsync(user, register.Password);
            if (result.Succeeded)
            {
               
                await _userManager.AddToRoleAsync(user, "Student");
                                return Ok("Student registered successfully.");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }


            return BadRequest(ModelState);
        }



        [HttpPost("admin-student")]
        public async Task<IActionResult> RegisterAdmin(RegisterDtoRole register)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Check if username already exists
            var existingUser = await _userManager.FindByNameAsync(register.UserName);

            if (existingUser != null)
            {
                return BadRequest(new
                {
                    message = "Username already exists."
                });
            }
            // Create user object
            ApplicationUser user = new ApplicationUser
            {
                UserName = register.UserName,
                Address = register.Address

            };
            //Add user to database
            IdentityResult result = await _userManager.CreateAsync(user, register.Password);
            if (result.Succeeded)
            {
                //Add Roles
                await _userManager.AddToRoleAsync(user, "Admin");
                return Ok("Admin registered successfully.");
            }
            else
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }


            return BadRequest(ModelState);
        }
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDTO login)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

          
            var user = await _userManager.FindByNameAsync(login.UserName);

            if (user == null)
                return Unauthorized("Invalid username or password");

           
            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                login.Password,
                false
            );

            if (!result.Succeeded)
                return Unauthorized("Invalid username or password");

            var roles = await _userManager.GetRolesAsync(user);

          
            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.UserName),  
        new Claim(ClaimTypes.NameIdentifier, user.Id),
        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
    };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("This is my secret key for JWT token generation")
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

           
            var token = new JwtSecurityToken(
                issuer: "http://localhost:5011/",  
                audience: "http://localhost:5015/",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30), 
                signingCredentials: creds
            );

            var refreshToken = new RefreshToken
            {
                Token = TokenCreation.GenerateRefreshToken(),
                UserId = user.Id,
                Expires = DateTime.UtcNow.AddDays(7),
                IsRevoked = false
            };

            await _refreshRepo.AddAsync(refreshToken);
            await _refreshRepo.SaveAsync();

            return Ok(new
            {
                accessToken = new JwtSecurityTokenHandler().WriteToken(token),
                refreshToken = refreshToken.Token,
                expiresAt = token.ValidTo,
                roles
            });
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout(TokenDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.RefreshToken))
                return BadRequest("Refresh token is required");

            // 1. Get token from DB
            var storedToken = await _refreshRepo.GetByTokenAsync(dto.RefreshToken);

            if (storedToken == null)
                return NotFound("Token not found");

            // 2. Revoke token (Cancel)
            storedToken.IsRevoked = true;

            // 3. Save changes
            await _refreshRepo.SaveAsync();

            return Ok(new
            {
                message = "Logged out successfully"
            });
        }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh(TokenDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.RefreshToken))
                return BadRequest("Refresh token is required");

            var storedToken = await _refreshRepo.GetByTokenAsync(dto.RefreshToken);

            if (storedToken == null)
                return Unauthorized("Invalid refresh token");

            if (storedToken.IsRevoked)
                return Unauthorized("Token revoked");

            if (storedToken.Expires < DateTime.UtcNow)
                return Unauthorized("Token expired");

            var user = await _userManager.FindByIdAsync(storedToken.UserId);

            if (user == null)
                return Unauthorized();

            var roles = await _userManager.GetRolesAsync(user);

            var claims = new List<Claim>
    {
        new Claim(ClaimTypes.Name, user.UserName),
        new Claim(ClaimTypes.NameIdentifier, user.Id)
    };

            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes("This is my secret key for JWT token generation")
            );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var newToken = new JwtSecurityToken(
                issuer: "http://localhost:5011/",
                audience: "http://localhost:5015/",
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(30),
                signingCredentials: creds
            );

            return Ok(new
            {
                accessToken = new JwtSecurityTokenHandler().WriteToken(newToken),
                refreshToken = storedToken.Token
            });
        }

        [HttpPost("add-role")]
        public async Task<IActionResult> AddRole(string userName, string role)
        {
            var user = await _userManager.FindByNameAsync(userName);

            if (user == null)
                return NotFound("User not found");
        

            var hasRole = await _userManager.IsInRoleAsync(user, role);

            if (hasRole)
                return BadRequest("User already has this role");

 
            var result = await _userManager.AddToRoleAsync(user, role);

            if (!result.Succeeded)
                return BadRequest(result.Errors);

            return Ok(new
            {
                message = "Role added successfully",
                user = user.UserName,
                role = role
            });
        }
    }
}
