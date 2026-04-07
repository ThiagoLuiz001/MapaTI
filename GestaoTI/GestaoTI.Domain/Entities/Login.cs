using GestaoTI.Domain.Entities.Commons;


namespace GestaoTI.Domain.Entities
{
    public class Login : Dbo
    {
        

        public string Email { get; private set; }  = string.Empty;
        public string Password { get; private set; } = string.Empty;
        public string UserName { get; private set; } = string.Empty;
        public bool IsAdmin { get; private set; }

        public Login(string email, string password, string userName, bool isAdmin)
        {
            Email = email;
            Password = password;
            UserName = userName;
            IsAdmin = isAdmin;
        }

        public bool PasswordCorrect(string password)
        {
            return Password.GetHashCode().Equals(password.GetHashCode());
        }
    }
}
