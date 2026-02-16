
using System;
using System.Collections.Generic;
using System.Text;

namespace SportStoreApp
{
    class Program
    {
        static ProductRepository productRepo = new ProductRepository();
        static UserRepository userRepo = new UserRepository();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            AuthorizationMenu();
            ProductMenu();
        }

        // ---------------- АВТОРИЗАЦІЯ ----------------

        static void AuthorizationMenu()
        {
            while (true)
            {
                Console.WriteLine("1. Вхід");
                Console.WriteLine("2. Реєстрація");
                Console.Write("Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    if (Login()) break;
                }
                else if (choice == "2")
                {
                    Register();
                }
            }
        }

        static bool Login()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Пароль: ");
            string password = Console.ReadLine();
            string hash = PasswordHasher.Hash(password);

            List<User> users = userRepo.GetAll();

            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Email == email && users[i].PasswordHash == hash)
                {
                    Console.WriteLine("Вхід успішний!\n");
                    return true;
                }
            }

            Console.WriteLine("Невірні дані!\n");
            return false;
        }

        static void Register()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine();

            List<User> users = userRepo.GetAll();

            for (int i = 0; i < users.Count; i++)
            {
                if (users[i].Email == email)
                {
                    Console.WriteLine("Такий email вже існує!\n");
                    return;
                }
            }

            Console.Write("Пароль: ");
            string password = Console.ReadLine();
            string hash = PasswordHasher.Hash(password);

            int id = IdGenerator.Generate("users.csv");
            userRepo.Add(new User(id, email, hash));

            Console.WriteLine("Реєстрація успішна!\n");
        }

        // ---------------- МЕНЮ ТОВАРІВ ----------------

        static void ProductMenu()
        {
            while (true)
            {
                Console.WriteLine("\n=== МЕНЮ МАГАЗИНУ ===");
                Console.WriteLine("1. Додати товар");
                Console.WriteLine("2. Переглянути товари");
                Console.WriteLine("3. Пошук");
                Console.WriteLine("4. Редагувати");
                Console.WriteLine("5. Видалити");
                Console.WriteLine("6. Купити");
                Console.WriteLine("7. Сортувати за ціною");
                Console.WriteLine("8. Статистика");
                Console.WriteLine("0. Вихід");
                Console.Write("Вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddProduct(); break;
                    case "2": ShowProducts(); break;
                    case "3": Search(); break;
                    case "4": Edit(); break;
                    case "5": Delete(); break;
                    case "6": Buy(); break;
                    case "7": Sort(); break;
                    case "8": Statistics(); break;
                    case "0": return;
                }
            }
        }

        static void AddProduct()
        {
            Console.Write("Назва: ");
            string name = Console.ReadLine();

            Console.Write("Ціна: ");
            double price;
            if (!double.TryParse(Console.ReadLine(), out price)) return;

            Console.Write("Кількість: ");
            int qty;
            if (!int.TryParse(Console.ReadLine(), out qty)) return;

            Console.Write("Категорія: ");
            string cat = Console.ReadLine();

            int id = IdGenerator.Generate("products.csv");

            productRepo.Add(new Product(id, name, price, qty, cat));
        }

        static void ShowProducts()
        {
            List<Product> products = productRepo.GetAll();

            Console.WriteLine("\nID   | Назва           | Ціна      | К-сть | Категорія");
            Console.WriteLine("----------------------------------------------------------");

            for (int i = 0; i < products.Count; i++)
                Console.WriteLine(products[i]);
        }

        static void Search()
        {
            Console.Write("Назва для пошуку: ");
            string query = Console.ReadLine().ToLower();

            List<Product> products = productRepo.GetAll();

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Name.ToLower().Contains(query))
                    Console.WriteLine(products[i]);
            }
        }

        static void Delete()
        {
            Console.Write("ID для видалення: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) return;

            List<Product> products = productRepo.GetAll();

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    products.RemoveAt(i);
                    break;
                }
            }

            productRepo.SaveAll(products);
        }

        static void Edit()
        {
            Console.Write("ID для редагування: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) return;

            List<Product> products = productRepo.GetAll();

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    Console.Write("Нова ціна: ");
                    double price;
                    if (double.TryParse(Console.ReadLine(), out price))
                        products[i].Price = price;

                    Console.Write("Нова кількість: ");
                    int qty;
                    if (int.TryParse(Console.ReadLine(), out qty))
                        products[i].Quantity = qty;

                    break;
                }
            }

            productRepo.SaveAll(products);
        }

        static void Buy()
        {
            Console.Write("ID товару: ");
            int id;
            if (!int.TryParse(Console.ReadLine(), out id)) return;

            List<Product> products = productRepo.GetAll();

            for (int i = 0; i < products.Count; i++)
            {
                if (products[i].Id == id)
                {
                    Console.Write("Кількість: ");
                    int qty;
                    if (!int.TryParse(Console.ReadLine(), out qty)) return;

                    if (products[i].Quantity >= qty)
                    {
                        products[i].Quantity -= qty;
                        Console.WriteLine("Купівля успішна!");
                    }

                    break;
                }
            }

            productRepo.SaveAll(products);
        }

        static void Sort()
        {
            List<Product> products = productRepo.GetAll();

            for (int i = 0; i < products.Count - 1; i++)
                for (int j = 0; j < products.Count - i - 1; j++)
                    if (products[j].Price > products[j + 1].Price)
                    {
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }

            productRepo.SaveAll(products);
        }

        static void Statistics()
        {
            List<Product> products = productRepo.GetAll();

            if (products.Count == 0) return;

            double sum = 0;
            double min = products[0].Price;
            double max = products[0].Price;

            for (int i = 0; i < products.Count; i++)
            {
                sum += products[i].Price;

                if (products[i].Price < min) min = products[i].Price;
                if (products[i].Price > max) max = products[i].Price;
            }

            Console.WriteLine("Кількість товарів: " + products.Count);
            Console.WriteLine("Мін ціна: " + min);
            Console.WriteLine("Макс ціна: " + max);
            Console.WriteLine("Середня: " + sum / products.Count);
        }
    }
}