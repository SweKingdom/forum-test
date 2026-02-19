

namespace Forum.Ui.Services
{
   
    public interface ITokenStore
    {
      
        string? AccessToken { get; }

     
        void SetToken(string? token);

      
        event Action? Changed;
    }
}
