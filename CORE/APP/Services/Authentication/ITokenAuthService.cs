using CORE.APP.Models.Authentication;
using System.Security.Claims;

namespace CORE.APP.Services.Authentication
{
    /// <summary>
    /// Provides token-based authentication operations.
    /// </summary>
    public interface ITokenAuthService
    {
        /// <summary>
        /// Returns a token response including JWT (access token) and refresh token.
        /// </summary>
        public TokenResponse GetTokenResponse(int userId, string userName, string[] userRoleNames, DateTime expiration, 
            string securityKey, string issuer, string audience, string refreshToken);

        /// <summary>
        /// Returns a new generated refresh token.
        /// </summary>
        public string GetRefreshToken();

        /// <summary>
        /// Extracts and returns a collection of claims from the specified access token (JWT).
        /// </summary>
        public IEnumerable<Claim> GetClaims(string token, string securityKey); 
    }
}
