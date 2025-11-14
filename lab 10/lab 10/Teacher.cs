using lab_10;

namespace Лабораторная_работа__10
{
    public class Teacher : Person, IInit, IComparable<Teacher>, ICloneable<Teacher>
    {
        private static Random rnd = new Random();
        private string obj;
        private int experience;
        private string[] objects = {
    "Математический анализ",
    "Линейная алгебра",
    "Дифференциальные уравнения",
    "Теория вероятностей",
    "Дискретная математика",
    "Программирование на C#",
    "Объектно-ориентированное программирование",
    "Базы данных",
    "Операционные системы",
    "Компьютерные сети",
    "Веб-разработка",
    "Мобильная разработка",
    "Искусственный интеллект",
    "Машинное обучение",
    "Кибербезопасность",
    "Алгоритмы и структуры данных",
    "Тестирование программного обеспечения",
    "Управление проектами",
    "Базы данных",
    "Компьютерная графика",
    "Архитектура компьютеров",
    "Системное программирование",
    "Теория алгоритмов",
    "Компиляторы",
    "Распределенные системы"
};

        public int Experience
        {
            get { return experience; }
            set
            {
                if (value > 50 || value < 0) throw new ArgumentOutOfRangeException("Стаж не может быть отрицательным и превышать 50");
                experience = value;
            }
        }

        public string Obj
        {
            get { return obj; }
            set
            {
                if (string.IsNullOrEmpty(obj))
                {
                    obj = "Не указан";
                    return;
                }
                obj = value;
            }
        }

        public Teacher() : base()
        {
            obj = "";
            experience = 0;
        }
        public Teacher(string name, int age, int id, string obj, int experience) : base(name, age, id)
        {
            Obj = obj;
            Experience = experience;
        }

        public Teacher(Teacher other) : base(other)
        {
            Obj = other.Obj;
            Experience = other.Experience;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Предмет: {Obj}, стаж: {Experience}");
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
            Console.WriteLine("Введите предмет преподавателя: ");
            string buf4 = Console.ReadLine();
            Obj = buf4;

            Console.WriteLine("Введите стаж преподавателя: ");
            string buf5 = Console.ReadLine();
            while (!int.TryParse(buf5, out int result))
            {
                Console.WriteLine("Введено неверное значение (число от 0 до 50), попробуйте снова");
                buf5 = Console.ReadLine();
            }
            Experience = int.Parse(buf5);

        }

        public override void RandomInit()
        {
            Name = names[rnd.Next(0, 50)];
            Age = rnd.Next(0, 80);
            Id = rnd.Next(100000, 1000000);

            Obj = objects[rnd.Next(0, 25)];
            Experience = rnd.Next(0, 50);

        }

        public override bool Equals(object obj)
        {
            base.Equals(obj);
            Teacher other = (Teacher)obj;
            return Obj == other.Obj && Experience == other.Experience;
        }

        public int CompareTo(Teacher other)
        {
            if (other == null) return 1;
            return Obj.CompareTo(other.Obj);
        }

        public override Teacher Clone()
        {
            return new Teacher(Name, Age, Id, Obj, Experience);
        }

        public override Teacher ShallowCopy()
        {
            return (Teacher)this.MemberwiseClone();
        }
    }
}
