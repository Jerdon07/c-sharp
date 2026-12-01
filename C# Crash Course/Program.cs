using C__Crash_Course.Models;
using C__Crash_Course.Services;

StudentService studentService = new();

bool isRunning = true;

while (isRunning)
{
    Console.Clear();

    Console.WriteLine("Student Record Generator\n");
    Console.WriteLine("1. View All Students");
    Console.WriteLine("2. Find Student");
    Console.WriteLine("3. Add Student");
    Console.WriteLine("4. Update Student");
    Console.WriteLine("5. Delete Student");
    Console.WriteLine("0. Exit");
    Console.Write("Enter option: ");

    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            await ViewAllStudentsAsync(studentService);
            break;
        case "2":
            await FindStudentAsync(studentService);
            break;
        case "3":
            await CreateStudentAsync(studentService);
            break;
        case "4":
            await UpdateStudentAsync(studentService);
            break;
        case "5":
            await DeleteStudentAsync(studentService);
            break;
        case "0":
            isRunning = false;
            break;
        default:
            Console.WriteLine("Invalid option");
            break;
    }

    if (isRunning)
    {
        Console.WriteLine("\nPress any key to continue...");
        Console.ReadKey();
    }
}

Console.WriteLine("Goodbye!");

static async Task ViewAllStudentsAsync(StudentService service)
{
    List<Student> students = await service.GetStudentsAsync();

    if (students.Count == 0)
    {
        Console.WriteLine("No student records found.");
        return;
    }

    foreach (var student in students)
    {
        Console.WriteLine(
            $"ID: {student.Id} | Name: {student.Name} | Grade: {student.Grade}"
        );
    }
}

static async Task FindStudentAsync(StudentService service)
{
    Console.Write("\nEnter student ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Student? student = await service.GetByIdAsync(id);

    if (student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    Console.WriteLine($"\nID: {student.Id}");
    Console.WriteLine($"Name: {student.Name}");
    Console.WriteLine($"Grade: {student.Grade}");
}

static async Task CreateStudentAsync(StudentService service)
{
    Console.Write("\nEnter student name: ");
    string name = Console.ReadLine() ?? "";

    Console.Write("Enter student grade: ");

    if (!double.TryParse(Console.ReadLine(), out double grade))
    {
        Console.WriteLine("Invalid grade.");
        return;
    }

    if (string.IsNullOrWhiteSpace(name) || grade < 60 || grade > 99)
    {
        Console.WriteLine("Invalid student information.");
        return;
    }

    Student student = await service.CreateAsync(name, grade);

    Console.WriteLine($"Student created successfully! ID: {student.Id}");
}

static async Task UpdateStudentAsync(StudentService service)
{
    Console.Write("\nEnter student ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Student? existingStudent = await service.GetByIdAsync(id);

    if (existingStudent is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    Console.Write($"Enter new name ({existingStudent.Name}): ");
    string name = Console.ReadLine() ?? "";

    Console.Write($"Enter new grade ({existingStudent.Grade}): ");

    if (!double.TryParse(Console.ReadLine(), out double grade))
    {
        Console.WriteLine("Invalid grade.");
        return;
    }

    if (string.IsNullOrWhiteSpace(name) || grade < 60 || grade > 99)
    {
        Console.WriteLine("Invalid student information");
        return;
    }

    bool updated = await service.UpdateAsync(id, name, grade);

    Console.WriteLine(
        updated ? "Student updated successfully!" : "Update failed."
    );
}

static async Task DeleteStudentAsync(StudentService service)
{
    Console.Write("\nEnter student ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Console.WriteLine("Invalid ID.");
        return;
    }

    Student? student = await service.GetByIdAsync(id);

    if (student is null)
    {
        Console.WriteLine("Student not found.");
        return;
    }

    Console.Write($"Delete {student.Name}? (Y/N): ");

    string? confirmation = Console.ReadLine();

    if (confirmation?.ToUpper() != "Y")
    {
        Console.WriteLine("Deletion cancelled.");
        return;
    }

    bool deleted = await service.DeleteAsync(id);

    Console.WriteLine(
        deleted ? "Student deleted successfully!" : "Deletion failed."
    );
}