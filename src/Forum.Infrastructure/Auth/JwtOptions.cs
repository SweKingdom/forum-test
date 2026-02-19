

namespace Forum.Infrastructure.Auth
{
    /// <summary>
    /// Strongly-typed configuration class for JWT (JSON Web Token) settings.
    ///
    /// Instances of this class are created automatically by the ASP.NET Core configuration
    /// system when the "Jwt" section of appsettings.json is bound via
    /// <c>services.Configure&lt;JwtOptions&gt;(configuration.GetSection("Jwt"))</c>.
    ///
    /// <see cref="JwtTokenService"/> receives an <c>IOptions&lt;JwtOptions&gt;</c> through
    /// constructor injection and reads these values when generating tokens.
    ///
    /// Using a strongly-typed POCO (rather than reading raw IConfiguration strings directly
    /// in JwtTokenService) keeps the service testable — tests can construct a JwtOptions
    /// object with known values and wrap it in <c>Options.Create()</c>.
    /// </summary>
    public class JwtOptions
    {

        public string Issuer { get; set; } = "";


        public string Audience { get; set; } = "";


        public string Key { get; set; } = "";

      
        public int ExpiresInMinutes { get; set; } = 1;
    }
}
