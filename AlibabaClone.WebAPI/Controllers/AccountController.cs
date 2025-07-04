using AlibabaClone.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        #region [ - Ctor - ]
        public AccountController(IUserContext userContext, IAccountService accountService)
        {                        
            _userContext = userContext;
            _accountService = accountService;
        }
        #endregion

        #region [ - Fields - ]
        private readonly IUserContext _userContext;
        private readonly IAccountService _accountService;
        #endregion

        #region [ - Action - ]

        #region [ - GetProfile() - ]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            Guid userId = _userContext.GetUserId();

            if (userId == Guid.Empty)
            {
                return Unauthorized();
            }

            var result = await _accountService.GetProfileAsync(userId);
            if (result.IsSuccess)
            {
                return Ok(result);
            }

            return result.Status switch
            {
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #endregion
    }
}
