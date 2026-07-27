
using System;

class Student
{
    public int rollNo;
    public string name;

    public void Display()
    {
        Console.WriteLine("Roll No : " + rollNo);
        Console.WriteLine("Name    : " + name);
    }
}

class Program
{
    static void Main(string[] args)
    {
        Student s = new Student();

        s.rollNo = 101;
        s.name = "leo dass";

        s.Display();

        Console.ReadKey();
    }
}