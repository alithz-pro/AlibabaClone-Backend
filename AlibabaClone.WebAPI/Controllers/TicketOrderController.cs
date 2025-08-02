using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Interfaces;
using AlibabaClone.Application.Result;
using AlibabaClone.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketOrderController : ControllerBase
    {

        #region [ - Ctor - ]
        public TicketOrderController(IUserContext userContext, ITransportationService transportationService, ITicketOrderService ticketOrderService)
        {
            _userContext = userContext;
            _transportationService = transportationService;
            _ticketOrderService = ticketOrderService;
        }
        #endregion

        #region [ - Fields - ]
        private readonly IUserContext _userContext;
        private readonly ITransportationService _transportationService;
        private readonly ITicketOrderService _ticketOrderService;
        #endregion

        #region [ - Actions - ]

        #region [ - CreateTicketOrder(CreateTicketOrderDto dto) - ]
        [HttpPost("create")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> CreateTicketOrder(CreateTicketOrderDTO createTicketOrder)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _ticketOrderService.CreateTicketOrderAsync(accountId, createTicketOrder);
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

        #region [ - DownloadPdf(long ticketOrderId) - ]
        [HttpGet("{ticketOrderId}/pdf")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> DownloadPdf(Guid ticketOrderId)
        {
            Guid accountId = _userContext.GetUserId();
            if (accountId == Guid.Empty) return Unauthorized();

            var result = await _ticketOrderService.GenerateTicketsPdfAsync(accountId, ticketOrderId);
            if (result.Data == null) return BadRequest(result.ErrorMessage);
            return result.Status switch
            {
                ResultStatus.Success => File(result.Data, "application/pdf", $"ticket-{ticketOrderId}.pdf"),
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