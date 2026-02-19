using System.Net.Http.Headers;

namespace Forum.Ui.Services
{
    public sealed class JwtMessageHandler(ITokenStore tokens) : DelegatingHandler
    {
        
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
         
            var token = tokens.AccessToken;

            if (!string.IsNullOrWhiteSpace(token))
            {
               
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

       
            return base.SendAsync(request, cancellationToken);
        }
    }
}
