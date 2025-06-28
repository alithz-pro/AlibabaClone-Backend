using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AlibabaClone.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        #region [ - Ctor - ]
        public AccountController()
        {

        }
        #endregion

        #region [ - Prop - ]

        #endregion

        #region [ - Action - ]

        #region [ -  - ]
        [Authorize(Roles = "User")]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            return Ok("Hey, your is empty right now");
        }
        #endregion

        #endregion
    }
}
