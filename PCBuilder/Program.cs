using System;
using System.Collections.Generic;
using System.Linq;

namespace PCBuilder
{
    public class PCComponent
    {
        public string Type { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public PCComponent(string type, string name, decimal price)
        {
            Type = type;
            Name = name;
            Price = price;
        }

        public override string ToString()
        {
            return $"{Type} │ {Name} │ {Price} р";
        }
    }

    public static class ComponentCatalog
    {
        public static readonly Dictionary<string, List<PCComponent>> Items =
            new Dictionary<string, List<PCComponent>>
            {
                ["CPU"] = new List<PCComponent>
            {
                new PCComponent("Процессор", "Intel Core i5-13400F", 18500m),
                new PCComponent("Процессор", "AMD Ryzen 5 7600", 22000m),
                new PCComponent("Процессор", "Intel Core i7-13700K", 39000m),
                new PCComponent("Процессор", "AMD Ryzen 7 7700X", 35000m)
            },
                ["GPU"] = new List<PCComponent>
            {
                new PCComponent("Видеокарта", "NVIDIA RTX 4060 8GB", 36000m),
                new PCComponent("Видеокарта", "NVIDIA RTX 4070 12GB", 55000m),
                new PCComponent("Видеокарта", "AMD RX 7800 XT 16GB", 52000m)
            },
                ["RAM"] = new List<PCComponent>
            {
                new PCComponent("Опер. память", "16 ГБ DDR4 3200MHz", 20985m),
                new PCComponent("Опер. память", "32 ГБ DDR4 3600MHz", 42000m),
                new PCComponent("Опер. память", "32 ГБ DDR5 6000MHz", 91000m)
            },
                ["PSU"] = new List<PCComponent>
            {
                new PCComponent("Блок питания", "550W 80+ Bronze", 5500m),
                new PCComponent("Блок питания", "750W 80+ Gold", 8500m),
                new PCComponent("Блок питания", "850W 80+ Gold Modular", 11000m)
            },
                ["Motherboard"] = new List<PCComponent>
            {
                new PCComponent("Мат. плата", "B760 (Intel)", 11000m),
                new PCComponent("Мат. плата", "Z790 (Intel)", 22000m),
                new PCComponent("Мат. плата", "B650 (AMD)", 14000m)
            },
                ["Storage"] = new List<PCComponent>
            {
                new PCComponent("Накопитель", "1 ТБ NVMe SSD", 6500m),
                new PCComponent("Накопитель", "2 ТБ NVMe SSD", 12000m),
                new PCComponent("Накопитель", "1 ТБ SSD + 2 ТБ HDD", 9500m)
            }
            };
    }

    public class PCAssembly
    {
        private readonly List<PCComponent> components = new List<PCComponent>();

        public void Add(PCComponent component) => components.Add(component);

        public decimal TotalPrice => components.Sum(c => c.Price);

        public void Show()
        {
            Console.WriteLine("Ваша сборка ПК:");
            Console.WriteLine($"{"Компонент"} │ {"Наименование"} │ {"Цена"}");
            Console.WriteLine("--------------------------------");

            foreach (var comp in components)
                Console.WriteLine(comp);

            Console.WriteLine("--------------------------------");
            Console.WriteLine($"{"ИТОГО:"} {TotalPrice} р");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("Сборка ПК");
            Console.WriteLine("Выберите комплектующие или введите свои.\n");
            Console.ResetColor();

            var assembly = new PCAssembly();
            string[] order = { "CPU", "GPU", "RAM", "PSU", "Motherboard", "Storage" };

            foreach (string key in order)
                ChooseComponent(key, assembly);

            assembly.Show();

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }

        static void ChooseComponent(string key, PCAssembly assembly)
        {
            string type = ComponentCatalog.Items[key][0].Type;

            Console.WriteLine($"\n{type.ToUpper()}:");
            Console.WriteLine("1 – Выбрать из каталога");
            Console.WriteLine("2 – Ввести вручную");
            Console.Write("Ваш выбор: ");

            if (!int.TryParse(Console.ReadLine(), out int choice) || (choice != 1 && choice != 2))
                choice = 2;

            if (choice == 1)
            {
                var list = ComponentCatalog.Items[key];
                Console.WriteLine("\nВарианты:");

                for (int i = 0; i < list.Count; i++)
                    Console.WriteLine($"  {i + 1}. {list[i].Name} → {list[i].Price} р");

                Console.Write("\nНомер: ");
                if (int.TryParse(Console.ReadLine(), out int n) && n >= 1 && n <= list.Count)
                {
                    assembly.Add(list[n - 1]);
                    return;
                }
                Console.WriteLine("Неверный номер → ручной ввод.");
            }

            Console.Write($"Название {type.ToLower()}: ");
            string name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) name = "Не указано";

            Console.Write("Цена (руб): ");
            decimal price = 0m;
            decimal.TryParse(Console.ReadLine(), out price);

            assembly.Add(new PCComponent(type, name, price));
        }
    }
}