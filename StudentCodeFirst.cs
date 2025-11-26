using System;
using System.Collections.Generic;

// ==========================
// Model: Student
// Represents a student in our database
// ==========================
public class Student
{
    public int StudentId { get; set; } // Primary key
    public string FirstName { get; set; } // Student's first name
    public string LastName { get; set; } // Student's last name
}

// ==========================
// Simulated DbContext
// Acts like a database context in Entity Framework
// ==========================
public class SchoolContext
{
    public List<Student> Students { get; set; } = new List<Student>(); // Collection of students

    // Simulate adding a student to the database
    public void Add(Student student)
    {
        student.StudentId = Students.Count + 1; // Auto-generate ID
        Students.Add(student);
    }

    // Simulate saving changes to the database
    public void SaveChanges()
    {
        // In real EF, this writes changes to the DB
        // Here, we just simulate
    }
}

// ==========================
// Main Program
// ==========================
public class Program
{
    public static void Main()
    {
        // Create a new "database" context
        var db = new SchoolContext();

        // Create a new student
        var student = new Student
        {
            FirstName = "John",
            LastName = "Doe"
        };

        // Add the student to the "database"
        db.Add(student);
        db.SaveChanges();

        // Display result to the console
        Console.WriteLine($"Student added: {student.FirstName} {student.LastName}, ID: {student.StudentId}");

        // Optional: show all students in the "database"
        Console.WriteLine("\nAll students in database:");
        foreach (var s in db.Students)
        {
            Console.WriteLine($"ID: {s.StudentId}, Name: {s.FirstName} {s.LastName}");
        }
    }
}
