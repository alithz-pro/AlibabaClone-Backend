using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.WebAPI.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        #region [ - Ctor - ]
        public AuthController(IAuthenticationService authenticationService, IJWTGenerator jwtGenerator)
        {
            _authenticationService = authenticationService;
            _jwtGenerator = jwtGenerator;
        }
        #endregion

        #region [ - Props - ]
        private readonly IAuthenticationService _authenticationService;
        private readonly IJWTGenerator _jwtGenerator;
        #endregion

        #region [ - Actions - ]

        #region [ - Register(RegisterRequestDTO registerRequest) - ]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterRequestDTO registerRequest)
        {
            var result = await _authenticationService.RegisterAsync(registerRequest);

            if (!result.IsSuccess)
            {
                return BadRequest(result.ErrorMessage);
            }

            var token = _jwtGenerator.GenerateToken(result.Data);
            var response = new AuthenticationResponseDTO
            {
                PhoneNumber = result.Data.PhoneNumber,
                Roles = result.Data.Roles,
                Token = token
            };

            return Ok(response);
        }
        #endregion

        #region [ - Login(LoginRequestDTO loginRequest) - ]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO loginRequest)
        {
            var result = await _authenticationService.LoginAsync(loginRequest);

            if (!result.IsSuccess)
            {
                return BadRequest(result.ErrorMessage);
            }

            var token = _jwtGenerator.GenerateToken(result.Data);
            var response = new AuthenticationResponseDTO
            {
                PhoneNumber = result.Data.PhoneNumber,
                Roles = result.Data.Roles,
                Token = token
            };

            return Ok(response);
        }
        #endregion

        #endregion
    }
}
