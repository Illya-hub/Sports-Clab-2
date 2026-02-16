
using System.Collections.Generic;
using System.IO;
namespace SportStoreApp
{
    class UserRepository
    {
        private string path = "users.csv";
        private string header = "Id,Email,PasswordHash";

        public UserRepository()
        {
            if (!File.Exists(path))
                File.WriteAllText(path, header + System.Environment.NewLine);
        }

        public List<User> GetAll()
        {
            List<User> users = new List<User>();
            string[] lines = File.ReadAllLines(path);

            if (lines.Length == 0 || lines[0] != header)
                return users;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length != 3) continue;

                int id;
                if (!int.TryParse(parts[0], out id)) continue;

                users.Add(new User(id, parts[1], parts[2]));
            }

            return users;
        }

        public void Add(User user)
        {
            File.AppendAllText(path, user.ToCsv() + System.Environment.NewLine);
        }
    }
}
