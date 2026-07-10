using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Encodings.Web;
namespace task13;
public static class JsonProcessor
{
    private static JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    public static string SerializeStudent(Student student)
    {
        return JsonSerializer.Serialize(student, Options);
    }

    public static Student DeserializeStudent(string json)
    {
        var student = JsonSerializer.Deserialize<Student>(json, Options);
        if (student == null)
        {
            throw new InvalidOperationException("Ошибка десериализации JSON.");
        }
        if (string.IsNullOrEmpty(student.FirstName))
        {
            throw new InvalidOperationException("Имя студента не может быть пустым.");
        }
        if (string.IsNullOrEmpty(student.LastName))
        {
            throw new InvalidOperationException("Фамилия студента не может быть пустой.");
        }

        if (student.BirthDate > DateTime.Now)
        {
            throw new InvalidOperationException("Некорректная дата рождения.");
        }
        foreach (var subject in student.Grades)
        {
            if (string.IsNullOrEmpty(subject.Name))
            {
                throw new InvalidOperationException("Название предмета не может быть пустым.");
            }
            if (subject.Grade < 1 || subject.Grade > 5)
            {
                throw new InvalidOperationException($"Оценка {subject.Grade} недопустима. ");
            }
        }
        return student;
    }

    public static void ToFile(Student student, string path)
    {
        var json = SerializeStudent(student);
        File.WriteAllText(path, json);
    }

    public static Student FromFile(string path)
    {
        if (!File.Exists(path))
            throw new FileNotFoundException($"Файл не найден: {path}");

        var json = File.ReadAllText(path);
        return DeserializeStudent(json);
    }
}