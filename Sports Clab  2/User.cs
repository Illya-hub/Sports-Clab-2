using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace SportStoreApp
{
    class User
    {
        public int Id;
        public string Email;
        public string PasswordHash;

        public User(int id, string email, string passwordHash)
        {
            Id = id;
            Email = email;
            PasswordHash = passwordHash;
        }

        public string ToCsv()
        {
            return Id + "," + Email + "," + PasswordHash;
        }
    }
}