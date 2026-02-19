
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Application.Interfaces;
using Forum.Infrastructure.Auth;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure.Auth
{
   
    public sealed class JwtTokenService(IOptions<JwtOptions> options) : IJwtTokenService
    {
        /// <summary>
        /// The resolved <see cref="JwtOptions"/> value, stored for use in <see cref="CreateAsync"/>.
        /// Calling <c>options.Value</c> once in the field initialiser (rather than inside the method)
        /// avoids repeated indirection through the IOptions wrapper on every token creation.
        /// </summary>
        private readonly JwtOptions _opt = options.Value;

        /// <summary>
        /// Creates a signed JWT access token containing identity and role claims for the given user.
        ///
        /// The returned token string is a compact, URL-safe Base64 representation of three parts:
        ///   Header  — algorithm and token type (e.g. { "alg": "HS256", "typ": "JWT" })
        ///   Payload — the claims (user ID, email, username, roles, expiry, etc.)
        ///   Signature — HMAC-SHA256 of header+payload, signed with the secret key
        ///
        /// Claims embedded in the token:
        ///   - JwtRegisteredClaimNames.Sub    ("sub")  — the user's Guid ID as a string.
        ///     "sub" (subject) is the standard JWT claim for the principal this token represents.
        ///   - JwtRegisteredClaimNames.Email  ("email") — the user's email address.
        ///   - ClaimTypes.NameIdentifier      — the user's Guid ID again, using the ASP.NET claim
        ///     type. Included for compatibility with ASP.NET Core's ClaimsPrincipal extensions
        ///     (e.g. User.GetUserId()). Both "sub" and NameIdentifier carry the same value.
        ///   - ClaimTypes.Name                — the user's username (display name).
        ///     Accessible in controllers via User.Identity.Name.
        ///   - ClaimTypes.Role (one per role)  — each of the user's roles (e.g. "User", "Admin").
        ///     The [Authorize(Roles = "Admin")] attribute reads these claims.
        ///
        /// Why is the return type Task&lt;string&gt; when the implementation is synchronous?
        /// The IJwtTokenService interface declares CreateAsync as async to allow future
        /// implementations that might need to call an external signing service or key vault
        /// asynchronously. This implementation is synchronous internally (JWT signing is CPU-bound,
        /// not I/O-bound), so it returns Task.FromResult() rather than using the async/await keywords,
        /// avoiding the overhead of creating a state machine for a trivially synchronous result.
        /// </summary>
        /// <param name="userId">
        /// The user's unique identifier (Guid). Embedded in both the "sub" and NameIdentifier claims.
        /// </param>
        /// <param name="email">
        /// The user's email address. Embedded in the "email" claim.
        /// </param>
        /// <param name="userName">
        /// The user's display/login name. Embedded in the ClaimTypes.Name claim. Accessible via
        /// <c>User.Identity.Name</c> in ASP.NET Core controllers.
        /// </param>
        /// <param name="roles">
        /// The list of role names assigned to this user (e.g. ["User", "Admin"]).
        /// Each role is added as a separate ClaimTypes.Role claim. An empty list is valid —
        /// the user will still receive a token but won't have any role-based access.
        /// </param>
        /// <returns>
        /// A <see cref="Task{String}"/> that resolves to the compact JWT token string.
        /// The string is suitable for returning directly in a login response body and for use
        /// in the "Authorization: Bearer &lt;token&gt;" HTTP header on subsequent requests.
        /// </returns>
        public Task<string> CreateAsync(Guid userId, string email, string userName, IList<string> roles)
        {
            // Build the list of claims that will be embedded in the token payload.
            // Claims are key-value pairs that describe the authenticated principal.
            var claims = new List<Claim>
            {
                // "sub" (subject) — the standard JWT claim identifying the user; stored as a Guid string.
                new(JwtRegisteredClaimNames.Sub, userId.ToString()),

                // "email" — the user's email address, useful for display and verification.
                new(JwtRegisteredClaimNames.Email, email),

                // ASP.NET Core's NameIdentifier claim — same value as "sub".
                // Required for User.FindFirstValue(ClaimTypes.NameIdentifier) to work correctly
                // in controllers and for [Authorize] policies that inspect the NameIdentifier claim.
                new(ClaimTypes.NameIdentifier, userId.ToString()),

                // ASP.NET Core's Name claim — the username.
                // Accessible via User.Identity?.Name in controllers without extra parsing.
                new(ClaimTypes.Name, userName)
            };

            // Add one ClaimTypes.Role claim for each role the user belongs to.
            // The [Authorize(Roles = "Admin")] attribute on API endpoints checks these claims.
            // AddRange + Select avoids repeated Add() calls while keeping the code concise.
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            // Create a SymmetricSecurityKey from the raw secret string stored in JwtOptions.
            // The key must be at least 256 bits (32 bytes) for HMAC-SHA256.
            // Encoding.UTF8.GetBytes converts the string to its byte representation.
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.Key));

            // Wrap the key with the signing algorithm to produce a SigningCredentials object.
            // SecurityAlgorithms.HmacSha256 tells the token handler to use HMAC with SHA-256
            // as the MAC algorithm — the industry-standard choice for symmetric JWT signing.
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Construct the JwtSecurityToken — the in-memory representation of the token.
            // JwtSecurityTokenHandler.WriteToken() below will serialise this to a compact string.
            var token = new JwtSecurityToken(
                issuer: _opt.Issuer,                                   // "iss" claim — who issued this token
                audience: _opt.Audience,                               // "aud" claim — intended recipient
                claims: claims,                                        // all the claims built above
                notBefore: DateTime.UtcNow,                            // "nbf" — token is invalid before now
                expires: DateTime.UtcNow.AddMinutes(_opt.ExpiresInMinutes), // "exp" — token expiry time
                signingCredentials: creds);                            // signs the token with our secret key

            // Serialise the JwtSecurityToken to the compact three-part string format:
            //   base64url(header).base64url(payload).base64url(signature)
            // Task.FromResult wraps the synchronous result in a completed Task to satisfy the
            // async interface contract without the overhead of an async state machine.
            return Task.FromResult(new JwtSecurityTokenHandler().WriteToken(token));
        }
    }
}
