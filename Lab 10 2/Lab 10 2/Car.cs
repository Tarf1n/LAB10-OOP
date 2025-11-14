using lab_10;

namespace Лабораторная_работа__10
{
    public class Car : IInit, ICloneable<Car>
    {
        private static Random rnd = new Random();
        private string brand;
        private int year;
        private double price;

        private string[] brands = { "Toyota", "BMW", "Mercedes", "Audi", "Ford", "Honda", "Hyundai", "Kia" };

        public string Brand
        {
            get => brand;
            set => brand = string.IsNullOrEmpty(value) ? "Неизвестно" : value;
        }

        public int Year
        {
            get => year;
            set => year = (value < 1900 || value > 2024) ? 2000 : value;
        }

        public double Price
        {
            get => price;
            set => price = value < 0 ? 0 : value;
        }

        public Car() { }

        public Car(string brand, int year, double price)
        {
            Brand = brand;
            Year = year;
            Price = price;
        }

        public void Init()
        {
            Console.Write("Введите марку автомобиля: ");
            string buf1 = Console.ReadLine();
            Brand = buf1;
            Console.Write("Введите год выпуска: ");
            string buf2 = Console.ReadLine();
            while (!int.TryParse(buf2, out int result))
            {
                Console.Write("Некорректное значение, попробуйте снова ");
                buf2 = Console.ReadLine();
            }
            Year = int.Parse(buf2);
            Console.Write("Введите цену: ");
            string buf3 = Console.ReadLine();
            while (!double.TryParse(buf3, out double result))
            {
                Console.Write("Некорректное значение, попробуйте снова ");
                buf3 = Console.ReadLine();
            }
            Price = int.Parse(buf3);
        }

        public void RandomInit()
        {
            Brand = brands[rnd.Next(brands.Length)];
            Year = rnd.Next(2000, 2024);
            Price = rnd.Next(500000, 5000000);
        }

        public Car Clone()
        {
            return new Car(Brand, Year, Price);
        }

        public Car ShallowCopy()
        {
            return (Car)this.MemberwiseClone();
        }

        public void Show()
        {
            Console.WriteLine($"Автомобиль: {Brand}, {Year} год, Цена: {Price:C}");
        }
    }
}