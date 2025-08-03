using AlibabaClone.Application.DTOs.AccountDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        #region [ - Ctor - ]
        public AccountController(IUserContext userContext,
                                 IAccountService accountService,
                                 IPersonService personService)
        {                        
            _userContext = userContext;
            _accountService = accountService;
            _personService = personService;
        }
        #endregion

        #region [ - Fields - ]
        private readonly IUserContext _userContext;
        private readonly IAccountService _accountService;
        private readonly IPersonService _personService;
        #endregion

        #region [ - Actions - ]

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

        #region [ - EditEmail([FromBody] UpdateEmailDTO updateEmail) - ]
        [HttpPut("email")]
        public async Task<IActionResult> EditEmail([FromBody] UpdateEmailDTO updateEmail)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _accountService.UpdateEmailAsync(accountId, updateEmail.NewEmail);
            return result.Status switch
            {
                ResultStatus.Success => NoContent(),
                ResultStatus.Error => BadRequest(result.ErrorMessage),
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - EditPassword([FromBody] UpdatePasswordDTO updatePassword) - ]
        [HttpPut("password")]
        public async Task<IActionResult> EditPassword([FromBody] UpdatePasswordDTO updatePassword)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _accountService.UpdatePasswordAsync(accountId, updatePassword.OldPassword, updatePassword.NewPassword);
            return result.Status switch
            {
                ResultStatus.Success => NoContent(),
                ResultStatus.Error => BadRequest(result.ErrorMessage),
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - UpsertBankDetail([FromBody] UpsertBankAccountDTO upsertBankAccount) - ]
        [HttpPost("bank-detail")]
        public async Task<IActionResult> UpsertBankDetail([FromBody] UpsertBankAccountDTO upsertBankAccount)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _accountService.UpsertBankAccountAsync(accountId, upsertBankAccount);
            return result.Status switch
            {
                ResultStatus.Success => NoContent(),
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - GetMyPeople() - ]
        [HttpGet("my-people")]
        public async Task<IActionResult> GetMyPeople()
        {
            Guid userId = _userContext.GetUserId();
            if (userId == Guid.Empty) return Unauthorized();

            var result = await _accountService.GetPeople(userId);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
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

        #region [ - UpsertAccountPerson([FromBody] PersonDTO person) - ]
        [HttpPost("account-person")]
        public async Task<IActionResult> UpsertAccountPerson([FromBody] PersonDTO person)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _personService.UpsertAccountPersonAsync(accountId, person);
            return result.Status switch
            {
                ResultStatus.Success => NoContent(),
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - UpsertPerson([FromBody] PersonDTO person) - ]
        [HttpPost("person")]
        public async Task<IActionResult> UpsertPerson([FromBody] PersonDTO person)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _personService.UpsertPersonAsync(accountId, person);
            return result.Status switch
            {
                ResultStatus.Success => NoContent(),
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - GetMyTravels() - ]
        [HttpGet("my-travels")]
        public async Task<IActionResult> GetMyTravels()
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _accountService.GetTravels(accountId);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }

            return result.Status switch
            {
                ResultStatus.Success => NoContent(),
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - GetTravelOrderDetails(Guid ticketOrderId) - ]
        [HttpGet("my-travels/{ticketOrderId}")]
        public async Task<IActionResult> GetTravelOrderDetails(Guid ticketOrderId)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _accountService.GetTicketOrderTravelersDetails(accountId, ticketOrderId);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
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

        #region [ - GetMyTransactions() - ]
        [HttpGet("my-transactions")]
        public async Task<IActionResult> GetMyTransactions()
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _accountService.GetAccountTransactions(accountId);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }

            return result.Status switch
            {
                ResultStatus.Success => NoContent(),
                ResultStatus.Unauthorized => Unauthorized(result.ErrorMessage),
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - TopUpAccount(TopUpDTO topUp) - ]
        [HttpPost("top-up")]
        public async Task<IActionResult> TopUpAccount(TopUpDTO topUp)
        {
            if (topUp.Amount <= 0) return BadRequest("Amount should be positive");
            Guid accountId = _userContext.GetUserId();
            if (accountId.Equals(Guid.Empty)) return Unauthorized();

            var result = await _accountService.TopUpAccount(accountId, topUp);
            if (result.IsSuccess) return Ok(result.Data);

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
