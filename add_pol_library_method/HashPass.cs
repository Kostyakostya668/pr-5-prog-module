using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace add_pol_library_method
{
    public class HashPass
    {
        public string hash(string password)
        {
            using (SHA256 sHA256hash = SHA256.Create())
            {
                byte[] sourceBytePassw = Encoding.UTF8.GetBytes(password);
                byte[] hashSourcePass = sHA256hash.ComputeHash(sourceBytePassw);
                string hashPass = BitConverter.ToString(hashSourcePass).Replace("-", String.Empty);
                return hashPass;
            }
        }

    }
}
