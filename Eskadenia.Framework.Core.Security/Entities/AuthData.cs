namespace Eskadenia.Framework.Core.Security
{
    /// <summary></summary>
    public class AuthData
    {
        /// <summary>Gets or sets the username.</summary>
        /// <value>The username.</value>
        public string Username { get; set; }
        /// <summary>Gets or sets the password.</summary>
        /// <value>The password.</value>
        public string Password { get; set; }
        /// <summary>Gets or sets the company identifier.</summary>
        /// <value>The company identifier.</value>
        public int CompanyId { get; set; }
        /// <summary>Gets or sets the branch identifier.</summary>
        /// <value>The branch identifier.</value>
        public int BranchId { get; set; }
        /// <summary>Gets or sets the session identifier.</summary>
        /// <value>The session identifier.</value>
        public string SessionId { get; set; }
        /// <summary>Gets or sets the timeout.</summary>
        /// <value>The timeout.</value>
        public string Timeout { get; set; }
        /// <summary>Gets or sets the client ip.</summary>
        /// <value>The client ip.</value>
        public string ClientIP { get; set; }
        /// <summary>Gets or sets a value indicating whether [check maximum session count].</summary>
        /// <value>
        ///   <c>true</c> if [check maximum session count]; otherwise, <c>false</c>.</value>
        public bool CheckMaxSessionCount { get; set; }
        /// <summary>Gets or sets the token.</summary>
        /// <value>The token.</value>
        public string Token { get; set; }

        public string AuthMessage { get; set; }

        public int LanguageId { get; set; }

        /// <summary>Gets or sets a value indicating whether the user is authenticated.</summary>
        /// <value><c>true</c> if authenticated; otherwise, <c>false</c>.</value>
        public bool IsAuthenticated { get; set; }
    }
}
