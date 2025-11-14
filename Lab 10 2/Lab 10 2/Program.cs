using lab_10;
using System;
using System.Runtime.Intrinsics.X86;
using Лабораторная_работа__10;
using static DemoApp.Program;

namespace DemoApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ДЕМОНСТРАЦИОННАЯ ПРОГРАММА ===\n");
            Person[] people = new Person[25];

            for (int i = 0; i < 10; i++)
            {
                Student student = new Student();
                student.RandomInit();
                people[i] = student;
            }

            for (int i = 10; i < 18; i++)
            {
                Teacher teacher = new Teacher();
                teacher.RandomInit();
                people[i] = teacher;
            }

            for (int i = 18; i < 25; i++)
            {
                Employee employee = new Employee();
                employee.RandomInit();
                people[i] = employee;
            }

            Console.WriteLine("\n1. ПРОСМОТР С ВИРТУАЛЬНЫМИ ФУНКЦИЯМИ (Show()):");

            for (int i = 0; i < people.Length; i++)
            {
                Console.Write($"[{i + 1}] ");
                people[i].Show();
                Console.WriteLine();
            }

            Console.WriteLine("\n2. ПРОСМОТР С ОБЫЧНЫМИ ФУНКЦИЯМИ:");

            for (int i = 0; i < people.Length; i++)
            {
                Console.Write($"[{i + 1}] ");
                ShowPersonInfo(people[i]);//обынчый ьвызов
            }

            int cntOfStudentsInPeople = 0;
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i] is Student)
                {
                    cntOfStudentsInPeople++;
                }
            }

            Student[] students = new Student[cntOfStudentsInPeople];
            int j = 0;
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i] is Student)
                {
                    students[j] = (Student)people[i];
                    j++;
                }
            }

            int cntOfTeachersInPeople = 0;
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i] is Teacher)
                {
                    cntOfTeachersInPeople++;
                }
            }

            Teacher[] teachers = new Teacher[cntOfTeachersInPeople];
            int k = 0;
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i] is Teacher)
                {
                    teachers[k] = (Teacher)people[i];
                    k++;
                }
            }

            int cntOfEmployeesInPeople = 0;
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i] is Employee)
                {
                    cntOfEmployeesInPeople++;
                }
            }

            Employee[] employees = new Employee[cntOfEmployeesInPeople];
            int h = 0;
            for (int i = 0; i < people.Length; i++)
            {
                if (people[i] is Employee)
                {
                    employees[h] = (Employee)people[i];
                    h++;
                }
            }

            Console.WriteLine("\n3. ЗАПРОСЫ");
            Console.WriteLine("Запрос N1: имена студентов на заданном курсе");
            Console.WriteLine("Введите курс, имена студентов которого нужно вывести на экран");
            string buf1 = Console.ReadLine();
            while (!int.TryParse(buf1, out int result))
            {
                Console.WriteLine("Введено неверное значение, попробуйте снова");
                buf1 = Console.ReadLine();
            }
            int queryStage = int.Parse(buf1);
            Query1(students, queryStage);


            Console.WriteLine("\nЗапрос N2: преподаватели со стажем в указанном диапазоне");
            Console.WriteLine("Введите нижнюю границу");
            string buf2 = Console.ReadLine();
            while(!int.TryParse(buf2, out int result))
            {
                Console.WriteLine("Введено неверное значение, попробуйте снова");
                buf2 = Console.ReadLine();
            }
            int requiredExperienceLow = int.Parse(buf2);

            Console.WriteLine("Введите верхнюю границу");
            string buf3 = Console.ReadLine();
            while (!int.TryParse(buf3, out int result))
            {
                Console.WriteLine("Введено неверное значение, попробуйте снова");
                buf3 = Console.ReadLine();
            }
            int requiredExperienceHigh = int.Parse(buf3);
            Query2(teachers, requiredExperienceLow, requiredExperienceHigh);


            Console.WriteLine("\nЗапрос N3: сотрудник указанной должности");
            Console.WriteLine("\nВыберите должность по номеру в списке:" +
                "\"1. Программист\",\r\n            \"2. Тестировщик\",\r\n            \"3. Аналитик\",\r\n            \"4. Дизайнер\",\r\n            \"5. Менеджер проекта\",\r\n            \"6. Системный администратор\",\r\n            \"7. Бизнес-аналитик\",\r\n            \"8. Архитектор ПО\",\r\n            \"9. DevOps инженер\",\r\n            \"10. Data Scientist\",\r\n            \"11. Веб-разработчик\",\r\n            \"12. Мобильный разработчик\",\r\n            \"13. Сетевой инженер\",\r\n            \"14. Специалист по безопасности\",\r\n            \"15. Технический писатель\",\r\n            \"16. Руководитель отдела\",\r\n            \"17. Консультант\",\r\n            \"18. Старший разработчик\",\r\n            \"19. Младший разработчик\",\r\n            \"20. Стажер\"");
            string buf4 = Console.ReadLine();
            while (!int.TryParse(buf4, out int result))
            {
                Console.WriteLine("Введено неверное значение, попробуйте снова");
                buf4 = Console.ReadLine();
            }
            while (int.Parse(buf4) < 1 || int.Parse(buf4) > 20)
            {
                Console.WriteLine("Впишите значений от 1 до 20");
                buf4 = Console.ReadLine();
            }
            int requiredPosition = int.Parse(buf4) - 1;
            Query3(employees, requiredPosition);

            Console.WriteLine("\n4. Сортировка по имени");
            Console.WriteLine("До сортировки: ");
            foreach (var person in people)
            {
                Console.WriteLine($"{person.Name}, возраст - {person.Age}");
            }
            Array.Sort(people);

            Console.WriteLine("\nПосле сортировки по имени:");
            foreach (var person in people)
            {
                Console.WriteLine($"{person.Name} (Возраст: {person.Age})");
            }

            Console.WriteLine("\n5. Сортировка по возрасту");
            Array.Sort(people, new PersonAgeCompare());

            Console.WriteLine("После сортировки по возрасту:");
            foreach (var person in people)
            {
                Console.WriteLine($"{person.Name} (Возраст: {person.Age})");
            }

            Console.WriteLine("\n6. Бинарный поиск");
            Array.Sort(people);

            Person searchPerson = new Person("Анна Козлова", 25, 123456);
            int index = Array.BinarySearch(people, searchPerson);

            if (index >= 0)
                Console.WriteLine($"Найден: {people[index].Name} на позиции {index}");
            else
                Console.WriteLine("Объект не найден");

            Console.WriteLine("\n7. IInit массив");
            IInit[] initArray = new IInit[8];

            initArray[0] = new Student();
            initArray[1] = new Car();
            initArray[2] = new Teacher();
            initArray[3] = new Employee();
            initArray[4] = new Car();
            initArray[5] = new Teacher();
            initArray[6] = new Employee();
            initArray[7] = new Student();

            Console.WriteLine("Инициализируем элементы массива");
            foreach (var item in initArray)
            {
                item.RandomInit();
            }

            Console.WriteLine("\nМассив IInit: ");
            for (int i = 0; i < initArray.Length; i++)
            {
                Console.WriteLine($"{i + 1}.");
                if (initArray[i] is Person person)
                {
                    person.Show();
                }
                else if (initArray[i] is Car car)
                {
                    car.Show();
                }
            }

            Console.WriteLine("\nДемонстрация метода Init() для первого элемента:");
            initArray[0].Init();
            if (initArray[0] is Person p)
                p.Show();
            else if (initArray[0] is Car c)
                c.Show();

            Console.WriteLine("\n7. Клонирование");
            Student originalStudent = new Student("Иван Петров", 20, 123856, 2, "Программная инженерия");

            Console.WriteLine("Оригинальный объект:");
            originalStudent.Show();

            Student clonedStudent = originalStudent.Clone();
            Console.WriteLine("\nГлубокое клонирование: ");
            clonedStudent.Show();

            Student shallowStudent = originalStudent.ShallowCopy();
            Console.WriteLine("\nПоверхностное копирование: ");
            shallowStudent.Show();


            Console.WriteLine("\n===== КОНЕЦ ПРОГРАММЫ =====");
        }

        static void ShowPersonInfo(Person person)
        {
            Console.WriteLine($"Тип: {person.GetType().Name}, Имя: {person.Name}, Возраст: {person.Age}, ID: {person.Id}");
        }

        static void Query1(Student[] students, int requiredStage)
        {
            int countOfStudents = 0;
            foreach (Student student in students)
            {
                if (student.Stage == requiredStage)
                {
                    Console.WriteLine($"Имя студента на {requiredStage} курсе - {student.Name}");
                    countOfStudents++;
                }
            }
            if (countOfStudents == 0)
            {
                Console.WriteLine($"Не найдено студентов на {requiredStage} курсе");
            }
        }

        static void Query2(Teacher[] teachers, int requiredExperienceLow, int requiredExperienceHigh)
        {
            int countOfTeachers = 0;
            foreach (Teacher teacher in teachers)
            {
                if (teacher.Experience > requiredExperienceLow && teacher.Experience < requiredExperienceHigh)
                {
                    Console.WriteLine($"Имя преподавателя со стажем в указанном диапазоне - {teacher.Name} ({teacher.Experience} - стаж)");
                    countOfTeachers++;
                }
            }
            if (countOfTeachers == 0)
            {
                Console.WriteLine($"не найдено преподавателей со стажем в диапазоне от {requiredExperienceLow} до {requiredExperienceHigh}");
            }
        }

        static void Query3(Employee[] employees, int requiredPosition)
        {
            int countOfEmployees = 0;
            Employee temp = new Employee();
            foreach (Employee employee in employees)
            {
                if (employee.Position == employee.positions[requiredPosition])
                {
                    Console.WriteLine($"Имя сотрудника должности {employee.Position} - {employee.Name}");
                    countOfEmployees++;
                }
            }
            if (countOfEmployees == 0)
            {
                Console.WriteLine($"не найдено сотрудников {temp.positions[requiredPosition]} должности");
            }
        }

        public class PersonAgeCompare : IComparer<Person>
        {
            public int Compare(Person x, Person y)
            {
                if (x == null && y == null) return 0;
                if (x == null) return 0;
                if (y == null) return 0;

                return x.Age.CompareTo(y.Age);
            }
        }
    }
}