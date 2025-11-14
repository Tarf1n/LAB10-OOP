using lab_10;

namespace Лабораторная_работа__10
{
    public class Employee : Person, IInit, IComparable<Employee>, ICloneable<Employee>
    {
        private static Random rnd = new Random();
        private string position;
        private decimal salary;

        public string[] positions = {
            "Программист",
            "Тестировщик",
            "Аналитик",
            "Дизайнер",
            "Менеджер проекта",
            "Системный администратор",
            "Бизнес-аналитик",
            "Архитектор ПО",
            "DevOps инженер",
            "Data Scientist",
            "Веб-разработчик",
            "Мобильный разработчик",
            "Сетевой инженер",
            "Специалист по безопасности",
            "Технический писатель",
            "Руководитель отдела",
            "Консультант",
            "Старший разработчик",
            "Младший разработчик",
            "Стажер"
        };

        public string Position
        {
            get { return position; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    position = "Не указана";
                    return;
                }
                position = value;
            }
        }

        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value < 0 || value > 1000000)
                    throw new ArgumentOutOfRangeException("Зарплата должна быть от 0 до 1 000 000");
                salary = value;
            }
        }

        public Employee() : base()
        {
            position = "";
            salary = 0;
        }

        public Employee(string name, int age, int id, string position, decimal salary)
            : base(name, age, id)
        {
            Position = position;
            Salary = salary;
        }

        public Employee(Employee other) : base(other)
        {
            Position = other.Position;
            Salary = other.Salary;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Должность: {Position}, Зарплата: {Salary:C}");
        }

        public override void Init()
        {
            Console.WriteLine("Введите имя:");
            string buf1 = Console.ReadLine();
            this.Name = buf1;
            Console.WriteLine("Введите возраст:");
            string buf2 = Console.ReadLine();
            while (!int.TryParse(buf2, out int result))
            {
                Console.WriteLine("Введено неверное значение, попробуйте снова (целочисленное значение)");
                buf2 = Console.ReadLine();
            }
            this.Age = int.Parse(buf2);
            Console.WriteLine("Введите номер:");
            string buf3 = Console.ReadLine();
            while (!int.TryParse(buf3, out int result))
            {
                Console.WriteLine("Введено неверное значение, попробуйте снова (целочисленное значение)");
                buf3 = Console.ReadLine();
            }
            this.Id = int.Parse(buf3);

            Console.WriteLine("Введите должность сотрудника: ");
            string buf4 = Console.ReadLine();
            Position = buf4;

            Console.WriteLine("Введите зарплату сотрудника: ");
            string buf5 = Console.ReadLine();
            while (!decimal.TryParse(buf5, out decimal result) || result < 0 || result > 1000000)
            {
                Console.WriteLine("Введено неверное значение (число от 0 до 1 000 000), попробуйте снова");
                buf5 = Console.ReadLine();
            }
            Salary = decimal.Parse(buf5);
        }

        public override void RandomInit()
        {
            Name = names[rnd.Next(0, 50)];
            Age = rnd.Next(0, 80);
            Id = rnd.Next(100000, 1000000); 

            Position = positions[rnd.Next(positions.Length)];
            Salary = rnd.Next(30000, 150000);

        }

        public override bool Equals(object obj)
        {
            base.Equals(obj);
            Employee other = (Employee)obj;
            return Position == other.Position && Salary == other.Salary;
        }

        public int CompareTo(Employee other)
        {
            if (other == null) return 1;
            return Position.CompareTo(other.Position);
        }

        public override Employee Clone()
        {
            return new Employee(Name, Age, Id, Position, Salary);
        }

        public override Employee ShallowCopy()
        {
            return (Employee)this.MemberwiseClone();
        }
    }
}
