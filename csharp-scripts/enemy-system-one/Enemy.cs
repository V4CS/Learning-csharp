// Базовый класс для всех объектов
// Base class for all objects
using System;

namespace V4CS;

class Enemy
{
    protected string name = "NullEnemy";
    protected int mass = 60;
    protected int height = 170;

    public void PrintTest(string name, int mass, int height)
    {
        this.name = name;
        this.mass = mass;
        this.height = height;
        PrintTestBase();
    }
    public void PrintTestBase()
    {
        Console.WriteLine($"Имя: {this.name}, вес: {this.mass}кг, рост: {this.height}см");
    }
    public bool YesNo(string questions)
    {
        Console.Write(questions);
        string? enter = Console.ReadLine();
        if(enter == "да" || enter == "yes")
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
