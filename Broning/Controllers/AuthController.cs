using Broning.Data;
using Broning.Models.Domain;
using Broning.Models.DTO;
using Broning.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Broning.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ITokenRepository tokenRepository;
        private readonly BroningDbContext dbContext;

        public AuthController(UserManager<ApplicationUser> userManager, ITokenRepository tokenRepository, BroningDbContext dbContext)
        {
            this.userManager = userManager;
            this.tokenRepository = tokenRepository;
            this.dbContext = dbContext;
        }

        // GET ALl Users
        // GET: /api/Auth/
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> GetAll()
        {
            var users = await userManager.Users.ToListAsync();

            if (users == null)
            {
                NotFound();
            }

            return Ok(users);
        }

        // POST: /api/Auth/Register
        [HttpPost]
        [Route("Register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequestDto registerRequestDto)
        {
            var user = new ApplicationUser
            {
                UserName = registerRequestDto.Email,
                Email = registerRequestDto.Email,
                PhoneNumber = registerRequestDto.PhoneNumber,
                FullName = registerRequestDto.FullName,
                Gender = registerRequestDto.Gender
            };

            var result = await userManager.CreateAsync(user, registerRequestDto.Password);

            if (!result.Succeeded)
            {
                return BadRequest("Something went wrong");
            }

            await userManager.AddToRoleAsync(user, "Customer");

            return Ok("User registered successfully!");
        }


        // POST: /api/Auth/Login
        [HttpPost]
        [Route("Login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequestDto)
        {
            var user = await userManager.FindByEmailAsync(loginRequestDto.Email);

            if (user != null)
            {
                var checkPasswordResult = await userManager.CheckPasswordAsync(user, loginRequestDto.Password);

                if (checkPasswordResult)
                {
                    // Get roles for user
                    var roles = await userManager.GetRolesAsync(user);

                    if (roles != null)
                    {
                        // Create token

                        var jwtToken = tokenRepository.CreateJWTToken(user, roles.ToList());

                        var response = new LoginResponseDto
                        {
                            JwtToken = jwtToken
                        };

                        return Ok(response);
                    }
                }
            }

            return BadRequest("Username or password incorrect");
        }


        [HttpPost]
        [Route("UpgradeToProvider")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpgradeToProvider()
        {
            var user = await userManager.GetUserAsync(User);

            if (user == null)
                return BadRequest("User not found");

            // Check is it Provider
            var roles = await userManager.GetRolesAsync(user);
            if (roles.Contains("Provider"))
                return BadRequest("You are already a provider");

            // Add the role
            await userManager.AddToRoleAsync(user, "Provider");


            return Ok("Your role has been upgraded to Provider!");
        }
    }
}
