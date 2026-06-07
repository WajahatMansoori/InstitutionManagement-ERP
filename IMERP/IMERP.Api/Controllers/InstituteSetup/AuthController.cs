using IMERP.Application.DTOs.InstitueSetup.RequestDTO;
using IMERP.Application.Interfaces.InstituteSetup;
using Microsoft.AspNetCore.Mvc;
using Shared.Base;

namespace IMERP.Api.Controllers.InstituteSetup
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : BaseController
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO dto)
        {
            var response = await _authService.Login(dto);
            return GenerateResponse(response);
        }
    }
}