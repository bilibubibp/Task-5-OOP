using System;

class Pet
{
    private string name;
    private int energy;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public int Energy
    {
        get { return energy; }
        set
        {
            if (value < 0 || value > 100)
            {
                Console.WriteLine("Энергия должна быть от 0 до 100!");
                energy = Math.Max(0, Math.Min(100, value));
            }
            else
            {
                energy = value;
            }
        }
    }

    public Pet(string name, int energy)
    {
        Name = name;
        Energy = energy;
    }

    public void Play()
    {
        if (energy >= 20)
        {
            energy -= 20;
        }
        else
        {
            energy = 0;
        }
        Console.WriteLine($"{Name} играет, энергия: {Energy}.");
    }

    public void Rest()
    {
        if (energy <= 70)
        {
            energy += 30;
        }
        else
        {
            energy = 100;
        }
        Console.WriteLine($"{Name} отдыхает, энергия: {Energy}.");
    }
}

class Program5
{
    static void Main()
    {
        Pet pet1 = new Pet("Рекс", 80);
        pet1.Play();
        pet1.Rest();

        Pet pet2 = new Pet("Рекс", 150);
        pet2.Play();

        Console.ReadLine();
    }
}