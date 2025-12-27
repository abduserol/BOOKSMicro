namespace CORE.APP.Models.Authentication
{
    /// <summary>
    /// Represents the response to a TokenRequestBase, including the JWT (access token) and refresh token.
    /// </summary>
    public class TokenResponse
    {
        /// <summary>
        /// The generated JWT.
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// Gets or sets the refresh token assigned to the user.
        /// </summary>
        public string RefreshToken { get; set; }
    }
}
