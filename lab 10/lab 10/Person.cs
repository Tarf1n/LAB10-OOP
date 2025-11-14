using lab_10;

namespace Лабораторная_работа__10
{
    public class Person : IInit, IComparable<Person>, ICloneable<Person>
    {
        private static Random rnd = new Random();
        private string name;
        private int age;
        private int id;
        public string[] names = {
    "Иван Иванов",
    "Мария Петрова",
    "Сергей Сидоров",
    "Анна Козлова",
    "Дмитрий Смирнов",
    "Елена Кузнецова",
    "Алексей Попов",
    "Ольга Васильева",
    "Михаил Петров",
    "Наталья Новикова",
    "Андрей Морозов",
    "Татьяна Волкова",
    "Павел Алексеев",
    "Юлия Лебедева",
    "Владимир Семенов",
    "Светлана Егорова",
    "Николай Павлов",
    "Алина Ковалева",
    "Артем Орлов",
    "Екатерина Андреева",
    "Игорь Зайцев",
    "Марина Степанова",
    "Роман Макаров",
    "Виктория Никитина",
    "Антон Захаров",
    "Ксения Белова",
    "Станислав Яковлев",
    "Дарья Григорьева",
    "Юрий Романов",
    "Полина Воробьева",
    "Константин Сергеев",
    "Валерия Кузьмина",
    "Георгий Федоров",
    "Александра Королева",
    "Вадим Борисов",
    "Алена Полякова",
    "Тимофей Цветков",
    "Людмила Данилова",
    "Евгений Жуков",
    "Надежда Фролова",
    "Вячеслав Тимофеев",
    "Вероника Крылова",
    "Григорий Комарова",
    "Элина Артемьева",
    "Даниил Гусев",
    "Карина Титова",
    "Василий Калинин",
    "Диана Анисимова",
    "Олег Лазарев",
    "Лариса Одинцова"
};

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrEmpty(value)) throw new ArgumentNullException("Имя не может быть пустым");
                name = value;
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 0 || value > 100) throw new ArgumentOutOfRangeException("Возраст должен быть больше нуля и меньше 100");
                age = value;
            }
        }

        public int Id
        {
            get { return id; }
            set
            {
                if (value < 0) throw new ArgumentOutOfRangeException("Номер не может быть отрицательным");
                id = value;
            }
        }
        public Person()
        {
            name = "";
            age = 0;
            id = 0;
        }

        public Person(string n, int a, int i)
        {
            this.Name = n;
            this.Age = a;
            this.Id = i;
        }

        public Person(Person p)
        {
            this.Name = p.name;
            this.Age = p.age;
            this.Id = p.id;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Имя: {this.Name}, возраст: {this.Age}, номер: {this.Id}");
        }

        void IInit.Init()
        {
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
            }
        }

        void IInit.RandomInit()
        {
            Name = names[rnd.Next(0, 50)];
            Age = rnd.Next(0, 80);
            Id = rnd.Next(100000, 1000000);
        }

        public virtual void Init()
        {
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
            }
        }

        public virtual void RandomInit()
        {
            Name = names[rnd.Next(0, 50)];
            Age = rnd.Next(0, 80);
            Id = rnd.Next(100000, 1000000);
        }

        public virtual bool Equals(object obj)
        {
            if (obj == null) return false;
            Person other = (Person)obj;
            return Id == other.id && Age == other.age && Name == other.name;
        }

        public int CompareTo(Person other)
        {
            if (other == null) return 1;
            return string.Compare(Name, other.Name, StringComparison.Ordinal);
        }

        public virtual Person Clone()
        {
            return new Person(Name, Age, Id);
        }

        public virtual Person ShallowCopy()
        {
            return (Person)this.MemberwiseClone();
        }
    }
}