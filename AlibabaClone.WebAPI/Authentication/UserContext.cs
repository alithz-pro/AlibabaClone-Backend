using AlibabaClone.Application.Interfaces;
using System.Security.Claims;

namespace AlibabaClone.WebAPI.Authentication
{
    public class UserContext : IUserContext
    {
        #region [ - Ctor - ]
        public UserContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        #endregion

        #region [ - Variable - ]
        private readonly IHttpContextAccessor _httpContextAccessor;
        #endregion

        #region [ - Method - ]

        #region [ - GetUserId() - ]
        public Guid GetUserId()
        {
            var userIdStr = _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (Guid.TryParse(userIdStr, out var userId))
                return userId;

            throw new UnauthorizedAccessException("User ID not found in token.");
        }
        #endregion

        #endregion
    }
}
