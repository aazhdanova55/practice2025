using task13;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            Console.Write("Ввкдите имя: ");
            string firstName = Console.ReadLine()!;
            if (string.IsNullOrEmpty(firstName))
            {
                Console.WriteLine("Имя не может быть пустым!");
                return;
            }

            Console.Write("Введите фамилию: ");
            string lastName = Console.ReadLine()!;
            if (string.IsNullOrEmpty(lastName))
            {
                Console.WriteLine("Фамилия не может быть пустой!");
                return;
            }

            Console.Write("Дата рождения (дд.мм.гггг): ");
            DateTime birthDate;
            while (!DateTime.TryParseExact(Console.ReadLine(), "dd.MM.yyyy", null, System.Globalization.DateTimeStyles.None, out birthDate))
            {
                Console.Write("Неверный формат! ");
            }
            Console.Write("Введите кооличество предметов ");
            int count = int.Parse(Console.ReadLine()!);

            List<Subject> grades = new();

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nПредмет");

                Console.Write("Название: ");
                string name = Console.ReadLine()!;

                Console.Write("Оценка: ");
                if (!int.TryParse(Console.ReadLine(), out int grade) || grade < 1 || grade > 5)
                {
                    Console.WriteLine("Неверный формат! Оценка должна быть числом от 1 до 5.");
                    continue;
                }

                grades.Add(new Subject
                {
                    Name = name,
                    Grade = grade
                });
            }
    
            var student = new Student
            {
                FirstName = firstName,
                LastName = lastName,
                BirthDate = birthDate,
                Grades = grades
            };

            Console.WriteLine("\nСтудент создан");
            Console.WriteLine($"   Имя: {student.FirstName}");
            Console.WriteLine($"   Фамилия: {student.LastName}");
            Console.WriteLine($"   Дата рождения: {student.BirthDate:dd.MM.yyyy}");
            Console.WriteLine($"   Предметов: {student.Grades.Count}");

            Console.WriteLine("Сериализация объекта Student в JSON:");
            string json = JsonProcessor.SerializeStudent(student);
            Console.WriteLine(json);

            Console.WriteLine("Десериализация JSON обратно в объект:");
            var deserializedStudent = JsonProcessor.DeserializeStudent(json);
            Console.WriteLine($".  Имя: {deserializedStudent.FirstName}, Фамилия: {deserializedStudent.LastName}");
            Console.WriteLine($"   Дата рождения: {deserializedStudent.BirthDate:dd.MM.yyyy}");
            Console.WriteLine($"   Предметов: {deserializedStudent.Grades.Count}");
            Console.WriteLine();

            const string file = "student.json";
            JsonProcessor.ToFile(student, file);
            Console.WriteLine($"Данные сохранены в файл {file}.");
            Console.WriteLine();

            Student loadedStudent = JsonProcessor.FromFile(file);
            Console.WriteLine("\nЗагруженные данные:");
            Console.WriteLine($"Имя: {loadedStudent.FirstName}");
            Console.WriteLine($"Фамилия: {loadedStudent.LastName}");
            Console.WriteLine($"Дата рождения: {loadedStudent.BirthDate:dd.MM.yyyy}");

            Console.WriteLine("\nПредметы:");
            if (loadedStudent.Grades != null && loadedStudent.Grades.Any())
            {
                foreach (var subject in loadedStudent.Grades)
                {
                    Console.WriteLine($"  {subject.Name}  {subject.Grade}");
                }
            }
            else
            {
                Console.WriteLine("  нет предметов");
            }

            Console.WriteLine("\nJSON:");
            Console.WriteLine(JsonProcessor.SerializeStudent(loadedStudent));
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nОшибка: {ex.Message}");
        }
    }
}
