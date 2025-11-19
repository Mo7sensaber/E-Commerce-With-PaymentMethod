using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceAbastraction;
using Shared.UserDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Presentation.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthenticationController(IServiceManager manager) : ControllerBase
    {
        [HttpPost("Login")]
        public async Task<ActionResult<ReturnUserDto>> Login(LoginDto loginDto)
        {
            var Login = await manager.authentecationService.Login(loginDto);
            return Ok(Login);
        }

        [HttpPost("Register")]
        public async Task<ActionResult<ReturnUserDto>> Register(RegisterDto registerDto)
        {
            var Register = await manager.authentecationService.Register(registerDto);
            return Ok(Register);
        }
        [HttpGet("emailexists")]
        public async Task<ActionResult<bool>> CheckEmail(string email)
        {
            var Check=await manager.authentecationService.CheckEmailAsync(email);
            return Ok(Check);
        }
        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAddress()
        {
            var email=User.FindFirstValue(ClaimTypes.Email);
            var address= await manager.authentecationService.GetCurrentUserAddressAsync(email);
            return Ok(address);
        }
        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateUserAddress( AddressDto address)
        {
            var email = User.FindFirstValue(ClaimTypes.Email);
            var update= await manager.authentecationService.UpdateUserAddressAsync(email, address);
            return Ok(update);
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<ReturnUserDto>> GetCurrentUser()
        {
            var email=User.FindFirstValue(ClaimTypes.Email);
            var user =await manager.authentecationService.GetCurrentUserAsync(email!);
            return Ok(user);
        }

    }
}

