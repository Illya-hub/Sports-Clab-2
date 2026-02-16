using System;
using System.Collections.Generic;
using System.Text;

using System.IO;

namespace SportStoreApp
{
    class IdGenerator
    {
        public static int Generate(string path)
        {
            if (!File.Exists(path))
                return 1;

            string[] lines = File.ReadAllLines(path);
            int max = 0;

            for (int i = 1; i < lines.Length; i++)
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length == 0) continue;

                int id;
                if (int.TryParse(parts[0], out id))
                {
                    if (id > max)
                        max = id;
                }
            }

            return max + 1;
        }
    }
}