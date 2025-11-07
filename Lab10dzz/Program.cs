namespace Lab10dzz
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            //1
            var student = new
            {
                Name = "Дарья",
                Age = 17,
                Group = "ISP-231"
            };
            Console.WriteLine($"Имя: {student.Name}\nВозраст: {student.Age}\nГруппа: {student.Group}");
            var student1 = new[]
            {
                new{Name = "Вика",Age = 18,Group = "ISP-231"},
                new{Name = "Полина",Age = 18,Group = "ISP-231"},
                new{Name = "Данил",Age = 19,Group = "ISP-231"},
                new{Name = "Александр",Age = 17,Group = "ISP-233"},
                new{Name = "Софья",Age = 19,Group = "ISP-232"},
            };
            Console.WriteLine("------------------------------------");
            Console.WriteLine("| Имя         | Возраст | Группа   |");
            Console.WriteLine("------------------------------------");
            foreach (var i in student1)
            {
                Console.WriteLine($"| {i.Name,-10} | {i.Age,5}    | {i.Group,8} |");
            }
            Console.WriteLine("------------------------------------");
            //2
            Console.WriteLine();
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 };
            List<int> numb2 = numbers.FindAll(n => n % 2 == 0);
            List<int> numb3 = numbers.FindAll(n => n % 3 == 0);
            Console.WriteLine("Чётные числа");
            foreach (int i in numb2) { Console.Write($"{i} "); }
            Console.WriteLine();
            Console.WriteLine("Числа кратные 3");
            foreach (int i in numb3) { Console.Write($"{i} "); }
            Console.WriteLine();
            //3
            List<IPrintable> printables = new List<IPrintable>
            {
                new Book("Преступление и наказание",1879),
                new Magazine("Мурзилка",2000)
            };
            foreach (var i in printables)
            {
                i.PrintInfo();
            }
            //4
            Console.WriteLine();
            string[] city = new string[]
            {
                "Казань",
                "Кострома",
                "Волжский",
                "Псков",
                "Саратов"
            };
            var k = city.Where(n => n.StartsWith("К"));
            Console.WriteLine("Города на букву К");
            foreach (var i in k)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();
            Console.WriteLine();
            var length = city.OrderBy(n => n.Length);
            Console.WriteLine("Города отсортированные по длине");
            foreach (var i in length)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();
            Console.WriteLine();
            var c6 = city.Where(n => n.Length > 6);
            Console.WriteLine("Города длиной больше 6");
            foreach (var i in c6)
            {
                Console.Write($"{i} ");
            }
            Console.WriteLine();
            //5
            Console.WriteLine("Ждём данные...");
            int number = await GetDataAsync();
            Console.WriteLine("Данные получены!");
            Console.WriteLine($"Число: {number}");
            //6
            Console.WriteLine();
            List<IPerson> hum = new List<IPerson>
            {

                new Student("Вика",18,"ИСП-231"),
                new Student("Полина", 17, "ИСП-231"),
                new Student("Данил", 22, "ИСП-231"),
                new Teacher("Иван Иванович",50, "Химия"),
                new Teacher("Александр александрович",60, "Английский язык"),
                new Teacher("Николай Николаевич", 70, "Физкультура")
            };
            var s20 = hum
                .OfType<Student>()
                .Where(n => n.Age > 20)
                .ToList();
            Console.WriteLine("Студенты старше 20 лет");
            foreach (var i in s20)
            {
                i.GetDescription();
                Console.WriteLine();
            }
            var teachkaf = hum
                .OfType<Teacher>()
                .Where(n => n.Faculty == "Английский язык")
                .ToList();
            Console.WriteLine("Преподаватели с кафедры английского языка");
            foreach (var i in teachkaf)
            {
                i.GetDescription();
                Console.WriteLine();
            }
            var new1 = await LoadStudentsAsync();
            var res = new1
                .OrderBy(n => n.Name)
                .ToList();
            Console.WriteLine("Новые студенты (алфавиту)");
            foreach (var i in res)
            {
                i.GetDescription();
            }

        }
        public static async Task<int> GetDataAsync()
        {
            await Task.Delay(2000);
            return 24;
        }
        public static async Task<List<Student>> LoadStudentsAsync()
        {
            Console.WriteLine("Загрузка...");
            await Task.Delay(1300);
            return new List<Student>
            {
                new Student("Саша", 17, "ИСП-231"),
                new Student("Маша", 16, "ИСП-231"),
                new Student("Паша", 18, "ИСП-231")
            };
        }
    }
}
    

