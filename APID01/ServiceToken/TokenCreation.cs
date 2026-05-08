using System.Security.Cryptography;

namespace APID01.ServiceToken
{
    public class TokenCreation
    {
        public static string GenerateRefreshToken()
        {
            var random = new byte[64];  
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(random);

            return Convert.ToBase64String(random);
        }
    }
}
