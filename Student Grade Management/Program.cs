using System.Globalization;

Student student = new Student();

Console.WriteLine("Student Grade Management System");
Console.WriteLine("--------------------------------");

student.SetStudentId(PromptForRequiredText("Enter student ID: "));
student.SetName(PromptForRequiredText("Enter student name: "));

bool isRunning = true;

while (isRunning)
{
    DisplayMenu();
    string? choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddGrade(student);
            break;
        case "2":
            DisplayAverage(student);
            break;
        case "3":
            student.DisplayStudentDetails();
            break;
        case "4":
            isRunning = false;
            Console.WriteLine("Exiting the program.");
            break;
        default:
            Console.WriteLine("Invalid option. Please select 1, 2, 3, or 4.");
            break;
    }

    Console.WriteLine();
}

static void DisplayMenu()
{
    Console.WriteLine("Choose an option:");
    Console.WriteLine("1. Add a grade");
    Console.WriteLine("2. Display the student's average grade");
    Console.WriteLine("3. Display the student's details and grades");
    Console.WriteLine("4. Exit");
    Console.Write("Selection: ");
}

static string PromptForRequiredText(string prompt)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine("A value is required.");
    }
}

static void AddGrade(Student student)
{
    Console.Write("Enter a grade between 0 and 100: ");
    string? input = Console.ReadLine();

    if (!double.TryParse(input, NumberStyles.Float, CultureInfo.InvariantCulture, out double grade) &&
        !double.TryParse(input, out grade))
    {
        Console.WriteLine("Invalid grade. Please enter a numeric value.");
        return;
    }

    if (student.AddGrade(grade))
    {
        Console.WriteLine("Grade added successfully.");
        return;
    }

    Console.WriteLine("Grade must be between 0 and 100.");
}

static void DisplayAverage(Student student)
{
    double? averageGrade = student.GetAverageGrade();

    if (averageGrade is null)
    {
        Console.WriteLine("No grades have been entered yet.");
        return;
    }

    Console.WriteLine($"Average grade: {averageGrade.Value:F2}");
}

public class Student
{
    private string studentId;
    private string name;
    private readonly List<double> grades;

    public Student()
    {
        studentId = string.Empty;
        name = string.Empty;
        grades = new List<double>();
    }

    public void SetStudentId(string id)
    {
        studentId = id.Trim();
    }

    public void SetName(string studentName)
    {
        name = studentName.Trim();
    }

    public bool AddGrade(double grade)
    {
        if (grade < 0 || grade > 100)
        {
            return false;
        }

        grades.Add(grade);
        return true;
    }

    public double? GetAverageGrade()
    {
        if (grades.Count == 0)
        {
            return null;
        }

        double total = 0;

        foreach (double grade in grades)
        {
            total += grade;
        }

        return total / grades.Count;
    }

    public void DisplayStudentDetails()
    {
        Console.WriteLine($"Student ID: {studentId}");
        Console.WriteLine($"Name: {name}");
        Console.WriteLine(
            grades.Count == 0
                ? "Grades: No grades entered"
                : $"Grades: {string.Join(", ", grades.Select(grade => grade.ToString("F2")))}");

        double? averageGrade = GetAverageGrade();
        Console.WriteLine(
            averageGrade is null
                ? "Average Grade: N/A"
                : $"Average Grade: {averageGrade.Value:F2}");
    }
}
