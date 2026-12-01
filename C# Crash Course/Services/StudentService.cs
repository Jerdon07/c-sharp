using C__Crash_Course.Models;

namespace C__Crash_Course.Services;

public class StudentService
{
    private readonly List<Student> _students = new();

    private int _nextId = 1;

    public async Task<List<Student>> GetStudentsAsync()
    {
        Console.WriteLine("\nRetrieving student records...\n");

        await Task.Delay(2000);

        return _students.ToList();
    }

    public async Task<Student?> GetByIdAsync(int id)
    {
        Console.WriteLine("\nSearching for the student...\n");

        await Task.Delay(2000);

        return _students.FirstOrDefault(s => s.Id == id);
    }

    public async Task<Student> CreateAsync(string name, double grade)
    {
        Console.WriteLine("\nCreating the student...\n");

        await Task.Delay(2000);

        var student = new Student
        {
            Id = _nextId++,
            Name = name,
            Grade = grade,
        };

        _students.Add(student);

        return student;
    }

    public async Task<bool> UpdateAsync(int id, string name, double grade)
    {
        Console.WriteLine("\nUpdating student record...\n");

        await Task.Delay(2000);

        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student is null) return false;

        student.Name = name;
        student.Grade = grade;

        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        Console.WriteLine("\nDeleting student record...\n");

        await Task.Delay(2000);

        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student is null) return false;

        _students.Remove(student);

        return true;
    }
}