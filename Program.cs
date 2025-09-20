using System;

// Абстрактные продукты
public interface IWall
{
    void Describe();
}

public interface IDoor
{
    void Describe();
}

// Конкретные продукты (обычный лабиринт)
public class StoneWall : IWall
{
    public void Describe()
    {
        Console.WriteLine("Каменная стена. Невозможно пройти.");
    }
}

public class WoodenDoor : IDoor
{
    public void Describe()
    {
        Console.WriteLine("Деревянная дверь. Можно открыть и пройти.");
    }
}

// Конкретные продукты (волшебный лабиринт)
public class MagicWall : IWall
{
    public void Describe()
    {
        Console.WriteLine("Волшебная стена. Может исчезнуть по заклинанию.");
    }
}

public class PortalDoor : IDoor
{
    public void Describe()
    {
        Console.WriteLine("Магическая дверь-портал. Переносит в другую часть лабиринта.");
    }
}

// Абстрактная фабрика
public interface IMazeFactory
{
    IWall CreateWall();
    IDoor CreateDoor();
}

// Конкретные фабрики
public class NormalMazeFactory : IMazeFactory
{
    public IWall CreateWall() => new StoneWall();
    public IDoor CreateDoor() => new WoodenDoor();
}

public class MagicMazeFactory : IMazeFactory
{
    public IWall CreateWall() => new MagicWall();
    public IDoor CreateDoor() => new PortalDoor();
}

// Клиент (Лабиринт)
public class Maze
{
    private readonly IWall wall;
    private readonly IDoor door;

    public Maze(IMazeFactory factory)
    {
        wall = factory.CreateWall();
        door = factory.CreateDoor();
    }

    public void Explore()
    {
        wall.Describe();
        door.Describe();
    }
}


class Program
{
    static void Main()
    {
        Console.WriteLine("Обычный лабиринт.");
        Maze normalMaze = new Maze(new NormalMazeFactory());
        normalMaze.Explore();

        Console.WriteLine("\nВолшебный лабиринт.");
        Maze magicMaze = new Maze(new MagicMazeFactory()); magicMaze.Explore();
        magicMaze.Explore();
        Console.ReadKey();
    }
}
