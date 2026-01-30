using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;

// 1. ОБОБЩЕННЫЙ ИНТЕРФЕЙС С ОПЕРАЦИЯМИ
public interface ICollectionOperations<T>
{
    void Add(T item);
    bool Remove(T item);
    IEnumerable<T> Find(Predicate<T> predicate);
    void ViewAll();
}

// 2. ОБОБЩЕННЫЙ КЛАСС CollectionType<T>
public class CollectionType<T> : ICollectionOperations<T> where T : class
{
    private List<T> _collection;

    public CollectionType()
    {
        _collection = new List<T>();
    }

    public CollectionType(IEnumerable<T> items)
    {
        _collection = new List<T>(items);
    }

    public void Add(T item)
    {
        try
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Cannot add null item to collection");

            _collection.Add(item);
            Console.WriteLine($"Item added successfully. Total items: {_collection.Count}");
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Error adding item: {ex.Message}");
            throw;
        }
        finally
        {
            Console.WriteLine("Add operation completed");
        }
    }

    public bool Remove(T item)
    {
        try
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item), "Cannot remove null item");

            bool removed = _collection.Remove(item);
            Console.WriteLine($"Remove operation: {(removed ? "Success" : "Item not found")}");
            return removed;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error removing item: {ex.Message}");
            throw;
        }
        finally
        {
            Console.WriteLine("Remove operation completed");
        }
    }

    public IEnumerable<T> Find(Predicate<T> predicate)
    {
        if (predicate == null)
            throw new ArgumentNullException(nameof(predicate));

        var results = _collection.FindAll(predicate);
        Console.WriteLine($"Found {results.Count} items matching the predicate");
        return results;
    }

    public void ViewAll()
    {
        Console.WriteLine($"=== Collection contains {_collection.Count} items ===");
        foreach (var item in _collection)
        {
            Console.WriteLine(item?.ToString() ?? "null");
        }
    }

    public int Count => _collection.Count;

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _collection.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range");

            return _collection[index];
        }
        set
        {
            if (index < 0 || index >= _collection.Count)
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range");

            _collection[index] = value ?? throw new ArgumentNullException(nameof(value));
        }
    }

    // 5. МЕТОДЫ СОХРАНЕНИЯ И ЧТЕНИЯ В ТЕКСТОВЫЙ ФАЙЛ
    public void SaveToFile(string filePath)
    {
        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var item in _collection)
                {
                    writer.WriteLine(item?.ToString());
                }
            }
            Console.WriteLine($"Collection successfully saved to text file: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving to text file: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Save to file operation completed");
        }
    }

    public void LoadFromFile(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File {filePath} not found");

            _collection.Clear();

            string[] lines = File.ReadAllLines(filePath);

            foreach (string line in lines)
            {
                if (typeof(T) == typeof(Circle))
                {
                    Circle circle = Circle.Parse(line);
                    _collection.Add(circle as T);
                }
                else
                {
                    // Для простых типов или неизвестных классов просто добавляем строку
                    _collection.Add(line as T);
                }
            }

            Console.WriteLine($"Collection successfully loaded from text file: {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading from file: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("Load from file operation completed");
        }
    }
}

// 4. ПОЛЬЗОВАТЕЛЬСКИЙ КЛАСС ИЗ ЛАБОРАТОРНОЙ №4 (Circle)
public class Circle
{
    public string Name { get; set; }
    public double Radius { get; private set; }
    public double X { get; set; }
    public double Y { get; set; }

    public Circle(double radius, double x = 0, double y = 0, string name = "Circle")
    {
        if (radius <= 0)
            throw new ArgumentException("Radius must be positive");

        Name = name;
        Radius = radius;
        X = x;
        Y = y;
    }

    public double Area() => Math.PI * Radius * Radius;

    public void Resize(double factor)
    {
        if (factor <= 0)
            throw new ArgumentException("Resize factor must be positive");
        Radius *= factor;
    }

    public void Move(double dx, double dy)
    {
        X += dx;
        Y += dy;
    }

    public override string ToString()
    {
        return string.Format(CultureInfo.InvariantCulture,
            "{0},{1},{2},{3},{4}",
            Name, Radius, X, Y, Area());
    }

    public static Circle Parse(string data)
    {
        try
        {
            var parts = data.Split(',');
            string name = parts[0];
            double radius = double.Parse(parts[1], CultureInfo.InvariantCulture);
            double x = double.Parse(parts[2], CultureInfo.InvariantCulture);
            double y = double.Parse(parts[3], CultureInfo.InvariantCulture);
            return new Circle(radius, x, y, name);
        }
        catch
        {
            throw new FormatException("Invalid circle data format");
        }
    }

    public override bool Equals(object obj)
    {
        if (obj is Circle other)
        {
            return Math.Abs(Radius - other.Radius) < 1e-9 &&
                   Math.Abs(X - other.X) < 1e-9 &&
                   Math.Abs(Y - other.Y) < 1e-9 &&
                   Name == other.Name;
        }
        return false;
    }

    public override int GetHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + Radius.GetHashCode();
            hash = hash * 23 + X.GetHashCode();
            hash = hash * 23 + Y.GetHashCode();
            hash = hash * 23 + (Name?.GetHashCode() ?? 0);
            return hash;
        }
    }
}

// ДЕМОНСТРАЦИОННАЯ ПРОГРАММА
class Program
{
    static void Main()
    {
        Console.WriteLine("=== ДЕМОНСТРАЦИЯ СОХРАНЕНИЯ В ТЕКСТОВЫЙ ФАЙЛ ===\n");

        var circleCollection = new CollectionType<Circle>();

        try
        {
            circleCollection.Add(new Circle(5.0, 1, 2, "Большой круг"));
            circleCollection.Add(new Circle(2.5, 3, 4, "Средний круг"));
            circleCollection.Add(new Circle(1.0, 0, 0, "Маленький круг"));
            circleCollection.ViewAll();

            string filePath = "circles.txt";
            circleCollection.SaveToFile(filePath);

            Console.WriteLine("\n--- Загрузка из текстового файла ---");
            var loadedCollection = new CollectionType<Circle>();
            loadedCollection.LoadFromFile(filePath);
            loadedCollection.ViewAll();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        Console.WriteLine("\n=== КОНЕЦ ДЕМОНСТРАЦИИ ===");
        Console.ReadKey();
    }
}
