using System.Security.Cryptography;
using System.Text;

namespace HotelReservation.Helpers
{
    // Passwords are never stored as plain text. We store a SHA-256 hash instead.
    public static class PasswordHelper
    {
        public static string Hash(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }
    }
}
