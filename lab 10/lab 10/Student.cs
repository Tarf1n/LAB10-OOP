using lab_10;

namespace Лабораторная_работа__10
{
    public class Student : Person, IInit, IComparable<Student>, ICloneable<Student>
    {
        private static Random rnd = new Random();
        private int stage;
        private string specialization;
        private string[] specializations = {
    "Информатика и вычислительная техника",
    "Программная инженерия",
    "Прикладная информатика",
    "Информационная безопасность",
    "Математика и компьютерные науки",
    "Физика",
    "Химия",
    "Биология",
    "Экономика",
    "Менеджмент",
    "Юриспруденция",
    "Психология",
    "Лингвистика",
    "Журналистика",
    "Дизайн",
    "Архитектура",
    "Строительство",
    "Машиностроение",
    "Электроэнергетика",
    "Биотехнологии"
};

        public int Stage
        {
            get { return stage; }
            set
            {
                if (value < 1 || value > 6) throw new ArgumentOutOfRangeException("Курс студента - от 1 до 5");
                stage = value;
            }
        }

        public string Specialization
        {
            get { return specialization; }
            set
            {
                if (string.IsNullOrEmpty(specialization))
                {
                    specialization = "Не указана";
                    return;
                }
                specialization = value;
            }
        }

        public Student() : base()
        {
            stage = 0;
            specialization = "";
        }

        public Student(string name, int age, int id, int stage, string specialization) : base(name, age, id)
        {
            Stage = stage;
            Specialization = specialization;
        }

        public Student(Student other) : base(other)
        {
            Stage = other.Stage;
            Specialization = other.Specialization;
        }

        public override void Show()
        {
            base.Show();
            Console.WriteLine($"Курс: {stage}, специальность: {specialization}");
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

            Console.WriteLine("Введите курс: ");
            string buf4 = Console.ReadLine();
            while (!int.TryParse(buf4, out int value))
            {
                Console.WriteLine("Введено неверное значение (цифра от 1 до 5), попробуйте снова");
                buf4 = Console.ReadLine();
            }
            Stage = int.Parse(buf4);

            Console.WriteLine("Введите специальность: ");
            string buf5 = Console.ReadLine();
            Specialization = buf5;

        }

        public override void RandomInit()
        {
            Name = names[rnd.Next(0, 50)];
            Age = rnd.Next(0, 80);
            Id = rnd.Next(100000, 1000000);

            Stage = rnd.Next(1, 5);
            Specialization = specializations[rnd.Next(0, 20)];

        }

        public override bool Equals(object obj)
        {
            base.Equals(obj);
            Student other = (Student)obj;
            return Stage == other.Stage && Specialization == other.Specialization;
        }

        public int CompareTo(Student other)
        {
            if (other == null) return 1;
            return Stage.CompareTo(other.Stage);
        }

        public override Student Clone()
        {
            return new Student(Name, Age, Id, Stage, Specialization);
        }

        public new Student ShallowCopy()
        {
            return (Student)this.MemberwiseClone();
        }
    }
}
