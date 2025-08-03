using AlibabaClone.Application.DTOs.TransactionDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "User")]
    public class CouponController : ControllerBase
    {
        #region [ - Ctor - ]
        public CouponController(IUserContext userContext, ICouponService couponService)
        {
            _userContext = userContext;
            _couponService = couponService;
        }
        #endregion

        #region [ - Fields - ]
        private readonly IUserContext _userContext;
        private readonly ICouponService _couponService;
        #endregion

        #region [ - Action - ]

        #region [ - ValidateCoupon(CouponValidationRequestDTO couponValidationRequest) - ]
        [HttpPost("validate")]
        public async Task<IActionResult> ValidateCoupon(CouponValidationRequestDTO couponValidationRequest)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _couponService.ValidateCouponAsync(accountId, couponValidationRequest);
            return result.Status switch
            {
                ResultStatus.Success => Ok(result.Data),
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