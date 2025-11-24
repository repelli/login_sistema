using System.Security.Cryptography;
using System.Text;

namespace LOGIN_SISTEMA
{
    
    public static class HashService
    {
        public static byte[] GerarHashBytes(string senha)
        {
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(senha));
            }
        }
    }
}




