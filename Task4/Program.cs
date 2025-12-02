using System;
using System.Collections.Generic;
using System.Linq;

class Book
{
    public string Title { get; set; }
    public double Price { get; set; }
}

class Student
{
    public string Name { get; set; }
}

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
        var squared = numbers.Select(n => n * n);
        foreach (var n in squared) Console.WriteLine(n);

        List<Book> books = new List<Book>
        {
            new Book { Title = "Book A", Price = 800 },
            new Book { Title = "Book B", Price = 1500 },
            new Book { Title = "Book C", Price = 1200 },
            new Book { Title = "Book D", Price = 500 }
        };
        var premiumBooks = books.Where(b => b.Price > 1000);
        foreach (var b in premiumBooks) Console.WriteLine(b.Title);

        List<Student> students = new List<Student>
        {
            new Student { Name = "Sameer" },
            new Student { Name = "Sajal" },
            new Student { Name = "Sushant" },
            new Student { Name = "Avash" },
            new Student { Name = "Pratik" },
            new Student { Name = "Prajwal" },
            new Student { Name = "Ribesh" },
            new Student { Name = "Soloman" }
        };
        var sortedStudents = students.OrderBy(s => s.Name);
        foreach (var s in sortedStudents) Console.WriteLine(s.Name);
    }
}