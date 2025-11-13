using System.Drawing;

namespace Praktika13
{
    //задание 1
    class Employee
    {
        public string Name { get; set; }
        public string Post { get; set; }
        public int Salary { get; set; }
        public string HireDate { get; set; }
        public Employee(string name, string post, int salary, string hireDate)
        {
            Name = name;
            Post = post;
            Salary = salary;
            HireDate = hireDate;
        }
    }
    class Manager : Employee
    {
        public int TeamSize { get; set; }
        public Manager(string name, string post, int salary, string hireDate, int teamSize) : base(name, post, salary, hireDate)
        {
            TeamSize = teamSize;
        }
        public void Meeteing() { Console.WriteLine("Проводится собрание."); }
    }
    class Developer : Employee
    {
        public string ProgrammingLanguage { get; set; }
        public Developer(string name, string post, int salary, string hireDate, string language) : base(name, post, salary, hireDate)
        {
            ProgrammingLanguage = language;
        }
        public void Coding() { Console.WriteLine("Пишется код."); }
    }
    class Director : Employee
    {
        public string Department { get; set; }
        public Director(string name, string post, int salary, string hireDate, string department) : base(name, post, salary, hireDate)
        {
            Department = department;
        }
        public void ApproveBudget() { Console.WriteLine("Бюджет увтерждается."); }
    }
    //задание 2
    abstract class BankAccount
    {
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string Owner { get; set; }
    }

    class CheckingAccount : BankAccount
    {
        public decimal OverdraftLimit { get; set; }
    }

    class SavingsAccount : BankAccount
    {
        public decimal InterestRate { get; set; }
    }

    class CreditAccount : BankAccount
    {
        public decimal CreditLimit { get; set; }
        public string DueDate { get; set; }
    }

    //задание 3
    class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Date { get; set; }
        public bool Availability { get; set; }
        public LibraryItem(string title, string author, string date, bool availability)
        {
            Title = title;
            Author = author;
            Date = date;
            Availability = availability;
        }
    }
    class Book : LibraryItem
    {
        public int Pages { get; set; }
        public string ISBN { get; set; }
        public Book(string title, string author, string date, bool availability, int pages, string isbn) : base(title, author, date, availability)
        {
            Pages = pages;
            ISBN = isbn;
        }
    }
    class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Periodicity { get; set; }
        public Magazine(string title, string author, string date, bool availability, int issueNumber, string periodicity) : base(title, author, date, availability)
        {
            IssueNumber = issueNumber;
            Periodicity = periodicity;
        }
    }
    class DVD : LibraryItem
    {
        public string Length { get; set; }
        public double Rating { get; set; }
        public DVD(string title, string author, string date, bool availability, string length, double rating) : base(title, author, date, availability)
        {
            Length = length;
            Rating = rating;
        }
    }
    class AudioBook : LibraryItem
    {
        public string Length { get; set; }
        public string Dictor { get; set; }
        public AudioBook(string title, string author, string date, bool availability, string length, string dictor) : base(title, author, date, availability)
        {
            Length = length;
            Dictor = dictor;
        }
    }
    //задание 4
    class Course
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Author { get; set; }
        public double Price { get; set; }
        public Course(string title, string description, string author, double price)
        {
            Title = title;
            Description = description;
            Author = author;
            Price = price;
        }
    }
    class VideoCourse : Course
    {
        public int CountVideos { get; set; }
        public double Length { get; set; }
        public VideoCourse(string title, string description, string author, double price, int videos, double length) : base(title, description, author, price)
        {
            CountVideos = videos;
            Length = length;
        }
    }
    class TextCourse : Course
    {
        public int CountChapters { get; set; }
        public double GeneralText { get; set; }
        public TextCourse(string title, string description, string author, double price, int countChapters, double generalText) : base(title, description, author, price)
        {
            CountChapters = countChapters;
            GeneralText = generalText;
        }
    }
    class InteractiveCourse : Course
    {
        public int CountExercise { get; set; }
        public string CheckingSystem { get; set; }
        public InteractiveCourse(string title, string description, string author, double price, int countExercise, string checkingSystem) : base(title, description, author, price)
        {
            CountExercise = countExercise;
            CheckingSystem = checkingSystem;
        }
    }
    //задание 5
    class Animal
    {
        public string Species { get; set; }
        public int Age { get; set; }
        public string Habitat { get; set; }
        public string Diet { get; set; }
    }
    class Mammal : Animal
    {
        public string FurType { get; set; }
        public int GestationPeriod { get; set; }
    }
    class Bird : Animal
    {
        public double Wingspan { get; set; }
        public string NestingType { get; set; }
    }
    class Reptile : Animal
    {
        public string SkinType { get; set; }
        public double EnvironmentTemperature { get; set; }
    }
    class Fish : Animal
    {
        public string ScaleType { get; set; }
        public int HabitatDepth { get; set; }
    }
    internal class Program
    {
        static void Main(string[] args)
        {

        }
    }
}
