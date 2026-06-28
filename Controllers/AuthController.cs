using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using RiskManagement.DTOs;
using RiskManagement.Models;
using RiskManagement.Services;

namespace RiskManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthentication authentication;

        public AuthController(IAuthentication authentication)
        {
            this.authentication = authentication;
        }

        [HttpPost("Register")]
        public async Task<ActionResult<User>> Register(UserDto userDto){

            var user = await authentication.RegisterAsync(userDto);

            if(user is null)
            {
                return BadRequest("Username already exist");
            }

            return Ok(user);
        }

        /* NOTES FOR THE DAY: 
        1. If I'm using aysnc await, I have to use Task<ActionResult<string>>.
        2. If I'm not using async await, I'll use ActionResult<string>.
        3. IActionResult does not collect types.
        4. ActionResult collect types.
         */

        [HttpPost("Login")]
        public async Task<ActionResult<TokenResponseDto>> Login(UserDto userDto)
        {
            var request = await authentication.LoginAsync(userDto);

            if(request is null)
            {
                return BadRequest("Invalid username or password");
            }

            return Ok(request);
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken(RefreshTokenRequestDto tokenRequestDto)
        {
            var response = await authentication.RefreshToken(tokenRequestDto);
            if(response is null || response.AccessToken is null || response.RefreshToken is null)
            {
                return Unauthorized("Invalid refresh token.");
            }

            return Ok(response);
        }
        
    }
}
