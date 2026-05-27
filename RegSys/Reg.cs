using System.Linq;

namespace RegSys
{
    public class Reg
    {
        public bool Val(string username, string password, string email)
        {
            if (string.IsNullOrWhiteSpace(username))
                return false;

            if (username.Length > 30)
                return false;

            if (password.Length < 8)
                return false;

            if (!password.Any(char.IsUpper))
                return false;

            if (!password.Any(char.IsLower))
                return false;

            if (!password.Any(char.IsDigit))
                return false;

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                return false;

            if (!email.Contains("@") || !email.Contains("."))
                return false;

            return true;
        }
    }
}