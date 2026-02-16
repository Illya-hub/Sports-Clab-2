using System;
using System.Collections.Generic;
using System.Text;


namespace SportStoreApp
{
    class PasswordHasher
    {
        public static string Hash(string password)
        {
            
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash =  (bytes);

            StringBuilder sb = new StringBuilder();

            for (int i = 0; i < hash.Length; i++)
                sb.Append(hash[i].ToString("x2"));

            return sb.ToString();
        }
    }
}