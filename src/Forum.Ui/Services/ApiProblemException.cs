using System.Text.Json;

namespace Forum.Ui.Services
{
    
    public class ApiProblemException : Exception
    {
       
        public int Status { get; init; }

        
        public ApiProblemException(string message, int status = 0) : base(message)
        {
            Status = status;
        }

        
        public static async Task<ApiProblemException> FromResponseAsync(HttpResponseMessage response)
        {
            
            var status = (int)response.StatusCode;

            try
            {
               
                var json = await response.Content.ReadAsStringAsync();

                
                
                var pd = JsonSerializer.Deserialize<ProblemDetailsDto>(
                    json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

               
                var msg = (pd?.Title ?? "Error") +
                          (pd?.Detail is null ? "" : $": {pd.Detail}");

                return new ApiProblemException(msg, status);
            }
            catch
            {
               
               
                return new ApiProblemException($"Request failed with status {status}", status);
            }
        }

       
       
        private record ProblemDetailsDto(string? Title, string? Detail, int? Status);
    }
}
