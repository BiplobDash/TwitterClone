using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using TwitterClone.Application.Dtos;
using TwitterClone.Application.Interfaces;
using TwitterClone.Application.Services;
using TwitterClone.Domain.Entities;

namespace TwitterClone.Api.Controllers
{

    // api/users
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AuthController : ControllerBase
    {

        private readonly IAutheService _autheService;

        public AuthController(IAutheService autheService) { 
            _autheService = autheService;
        }

        [HttpPost("/login")]
        [AllowAnonymous]
        public IActionResult Login([FromBody] LoginDto loginDto)
        {
            var authResponse = _autheService.Login(loginDto);

            if(authResponse is null)
            {
                return Unauthorized();
            }
            return Ok(authResponse);
        }

        // POST /api/auth/change-password
        [HttpPost("change-password")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public IActionResult ChangePassword( [FromBody] ChangePasswordDto changePasswordDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
            {
                return Unauthorized();
            }

            var changed = _autheService.ChangePassword(
                Guid.Parse(userId),
                changePasswordDto
            );

            if (!changed)
            {
                return BadRequest(new
                {
                    field = "currentPassword",
                    message = "Current password is incorrect."
                });
            }

            return NoContent();
        }

    }
}
