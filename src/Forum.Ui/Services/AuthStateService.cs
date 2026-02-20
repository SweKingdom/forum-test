using Forum.Ui.Services;

namespace UI.Services
{
    
    public class AuthStateService(ITokenStore tokenStore)
    {
        public Guid? UserId { get; private set; }

        
        public string? UserName { get; private set; }

        
        public string? Email { get; private set; }

       
        public List<string> Roles { get; private set; } = [];

        public bool IsLoggedIn => UserId.HasValue;

        
        public bool IsAdmin => Roles.Contains("Admin");

        
        public event Action? OnChange;

        
        public void SetUser(Guid id, string userName, string email, List<string> roles, string token)
        {
            
            UserId = id;
            UserName = userName;
            Email = email;
            Roles = roles;

           
            tokenStore.SetToken(token);

            
            OnChange?.Invoke();
        }

       
        public void Logout()
        {
            
            UserId = null;
            UserName = null;
            Email = null;
            Roles = [];

            
            tokenStore.SetToken(null);

            
            OnChange?.Invoke();
        }
    }
}
