

namespace Forum.Infrastructure.Auth
{
  
    public class JwtOptions
    {

        public string Issuer { get; set; } = "";


        public string Audience { get; set; } = "";


        public string Key { get; set; } = "";

      
        public int ExpiresInMinutes { get; set; } = 1;
    }
}
