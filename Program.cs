using System;

class Animal
{
    public void Eat()
    {
        Console.WriteLine("Animal is Eating");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Dog is Barking");
    }
}


interface IRun
{
    void Run();
}


interface ISwim
{
    void Swim();
}


class Puppy : Dog, IRun, ISwim
{
    public void Run()
    {
        Console.WriteLine("Puppy is Running");
    }

    public void Swim()
    {
        Console.WriteLine("Puppy is Swimming");
    }

    public void Play()
    {
        Console.WriteLine("Puppy is Playing");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Puppy p = new Puppy();

        p.Eat();

        p.Bark();

        p.Run();
        p.Swim();

        p.Play();

        Console.ReadKey();
    }
}