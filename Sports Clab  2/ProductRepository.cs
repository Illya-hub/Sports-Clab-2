using System;
using System.Collections.Generic;
using System.Text;

namespace SportStoreApp
{
    class ProductRepository
    {
        private string path = "products.csv";
        private string header = "Id,Name,Price,Quantity,Category";

        public ProductRepository()
        {
            if (!File.Exists(path))
                File.WriteAllText(path, header + Environment.NewLine);
        }

        public List<Product> GetAll()
        {
            List<Product> products = new List<Product>();
            string[] lines = File.ReadAllLines(path);

            if (lines.Length == 0 || lines[0] != header)
                return products;

            for (int i = 1; i < lines.Length; i++)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(lines[i])) continue;

                    string[] parts = lines[i].Split(',');
                    if (parts.Length != 5) continue;

                    int id, qty;
                    double price;

                    if (!int.TryParse(parts[0], out id)) continue;
                    if (!double.TryParse(parts[2], out price)) continue;
                    if (!int.TryParse(parts[3], out qty)) continue;

                    products.Add(new Product(id, parts[1], price, qty, parts[4]));
                }
                catch { continue; }
            }

            return products;
        }

        public void Add(Product product)
        {
            File.AppendAllText(path, product.ToCsv() + Environment.NewLine);
        }

        public void SaveAll(List<Product> products)
        {
            List<string> lines = new List<string>();
            lines.Add(header);

            for (int i = 0; i < products.Count; i++)
                lines.Add(products[i].ToCsv());

            File.WriteAllLines(path, lines);
        }
    }
}