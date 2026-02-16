using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace SportStoreApp
{
    class Product
    {
        public int Id;
        public string Name;
        public double Price;
        public int Quantity;
        public string Category;

        public Product(int id, string name, double price, int quantity, string category)
        {
            Id = id;
            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }

        public string ToCsv()
        {
            return Id + "," + Name + "," + Price + "," + Quantity + "," + Category;
        }

        public override string ToString()
        {
            return $"{Id,-4} | {Name,-15} | {Price,8:F2} грн | {Quantity,5} шт | {Category}";
        }
    }
}