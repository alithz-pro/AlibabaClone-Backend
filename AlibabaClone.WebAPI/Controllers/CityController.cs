using AlibabaClone.Application.DTOs.TransportationDTOs;
using AlibabaClone.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CityController : ControllerBase
    {
        #region [ - Ctor - ]
        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }
        #endregion

        #region [ - Prop - ]

        private readonly ICityService _cityService;

        #endregion

        #region [ - Action - ]

        #region [ - GetAllCities() - ]
        [HttpGet]
        public async Task<IActionResult> GetAllCities()
        {
            var result = await _cityService.GetCitiesAsync();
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

        #endregion
    }
}
