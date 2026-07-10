using Xunit;
using task13;
using System;
using System.IO;
using System.Linq;

namespace task13tests;

public class JsonProcessorTests
{
    [Fact]
    public void SerializeStudent_ShouldReturnJson()
    {
        var student = new Student
        {
            FirstName = "Иван",
            LastName = "Иванов",
            BirthDate = new DateTime(2007, 5, 16),
            Grades = new List<Subject>
            {
                new() { Name = "Алгебра", Grade = 5 },
                new() { Name = "Геометрия", Grade = 4 }
            }
        };
        string json = JsonProcessor.SerializeStudent(student);

        Assert.Contains("Иван", json);
        Assert.Contains("Иванов", json);
        Assert.Contains("16.05.2007", json);
        Assert.Contains("Алгебра", json);
        Assert.Contains("5", json);
    }
    [Fact]
    public void DeserializeStudent_ShouldReturnStudent()
    {
        string json = @"
        {
            ""FirstName"": ""Иван"",
            ""LastName"": ""Иванов"",
            ""BirthDate"": ""16.05.2007"",
            ""Grades"": [
                { ""Name"": ""Алгебра"", ""Grade"": 5 },
                { ""Name"": ""Геометрия"", ""Grade"": 4 }
            ]
        }";
        var student = JsonProcessor.DeserializeStudent(json);

        Assert.Equal("Иван", student.FirstName);
        Assert.Equal("Иванов", student.LastName);
        Assert.Equal(new DateTime(2007, 5, 16), student.BirthDate);
        Assert.Equal(2, student.Grades.Count);
        Assert.Equal("Алгебра", student.Grades[0].Name);
        Assert.Equal(5, student.Grades[0].Grade);
    }
    [Fact]
    public void SerializeStudent_ShouldIgnoreNull()
    {
        var student = new Student
        {
            FirstName = "Петр",
            LastName = null,
            BirthDate = new DateTime(1999, 12, 31),
            Grades = null
        };

        string json = JsonProcessor.SerializeStudent(student);

        Assert.DoesNotContain("\"LastName\"", json);
        Assert.DoesNotContain("\"Grades\"", json);
        Assert.Contains("\"FirstName\"", json);
        Assert.Contains("Петр", json);
        Assert.Contains("31.12.1999", json);
    }

    [Fact]
    public void SerializeStudent_ShouldUseCustomDateFormat()
    {
        var student = new Student
        {
            FirstName = "Авдотья",
            LastName = "Иванова",
            BirthDate = new DateTime(2001, 1, 1),
            Grades = new List<Subject>()
        };

        string json = JsonProcessor.SerializeStudent(student);

        Assert.Contains("\"01.01.2001\"", json);
        Assert.DoesNotContain("2001-01-01T00:00:00", json);
    }
    [Fact]
    public void SaveAndLoadFile_ShouldWorkCorrectly()
    {
        var student = new Student
        {
            FirstName = "Ольга",
            LastName = "Петрова",
            BirthDate = new DateTime(2002, 3, 10),
            Grades = new List<Subject>
            {
                new() { Name = "Физика", Grade = 4 }
            }
        };

        string file= "test_student.json";

        JsonProcessor.ToFile(student, file);

        var loadedStudent = JsonProcessor.FromFile(file);

        Assert.Equal(student.FirstName, loadedStudent.FirstName);
        Assert.Equal(student.LastName, loadedStudent.LastName);
        Assert.Equal(student.BirthDate, loadedStudent.BirthDate);
        Assert.Equal(student.Grades[0].Name, loadedStudent.Grades[0].Name);
        Assert.Equal(student.Grades[0].Grade, loadedStudent.Grades[0].Grade);

        if (File.Exists(file))
            File.Delete(file);
    }
}