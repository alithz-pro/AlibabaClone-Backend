using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransportationController : ControllerBase
    {
        #region [ - Ctor - ]
        public TransportationController(ITransportationService transportationService)
        {
            _transportationService = transportationService;
        }
        #endregion

        #region [ - Prop - ]

        private readonly ITransportationService _transportationService;

        #endregion

        #region [ - Actions - ]

        #region [ - SearchTransportations([FromQuery] TransportationSearchRequestDTO searchRequest) - ]
        [HttpPost("search")]
        public async Task<IActionResult> SearchTransportations([FromBody] TransportationSearchRequestDTO searchRequest)
        {
            if (searchRequest == null)
            {
                return BadRequest("Invalid search Request");
            }
            var result = await _transportationService.SearchTransportationsAsync(searchRequest);
            if (result.IsSuccess)
            {
                return Ok(result.Data);
            }
            return result.Status switch
            {
                ResultStatus.NotFound => NotFound(result.ErrorMessage),
                ResultStatus.ValidationError => BadRequest(result.ErrorMessage),
                _ => StatusCode(500, result.ErrorMessage)
            };
        }
        #endregion

        #region [ - GetTransportationSeats(Guid transportationId) - ]
        [HttpGet("{transportationId}/seats")]
        public async Task<IActionResult> GetTransportationSeats(Guid transportationId)
        {
            var result = await _transportationService.GetTransportationSeatsAsync(transportationId);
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

        #endregion
    }
}
