using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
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
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error while adding item: {ex.Message}");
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
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Error removing item: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error while removing item: {ex.Message}");
            throw;
        }
        finally
        {
            Console.WriteLine("Remove operation completed");
        }
    }

    public IEnumerable<T> Find(Predicate<T> predicate)
    {
        try
        {
            if (predicate == null)
                throw new ArgumentNullException(nameof(predicate), "Predicate cannot be null");
            
            var results = _collection.FindAll(predicate);
            Console.WriteLine($"Found {results.Count} items matching the predicate");
            return results;
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"Error in Find operation: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Unexpected error in Find operation: {ex.Message}");
            throw;
        }
        finally
        {
            Console.WriteLine("Find operation completed");
        }
    }

    public void ViewAll()
    {
        try
        {
            Console.WriteLine($"=== Collection contains {_collection.Count} items ===");
            foreach (var item in _collection)
            {
                Console.WriteLine(item?.ToString() ?? "null");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error viewing collection: {ex.Message}");
            throw;
        }
        finally
        {
            Console.WriteLine("View operation completed");
        }
    }

    public int Count => _collection.Count;
    
    public T this[int index]
    {
        get
        {
            try
            {
                return _collection[index];
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Index {index} is out of range. Collection has {_collection.Count} items.");
                throw;
            }
        }
        set
        {
            try
            {
                _collection[index] = value ?? throw new ArgumentNullException(nameof(value));
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"Index {index} is out of range. Collection has {_collection.Count} items.");
                throw;
            }
        }
    }

    // 5. МЕТОДЫ СОХРАНЕНИЯ И ЧТЕНИЯ ИЗ ФАЙЛА
    public void SaveToFile(string filePath)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                ReferenceHandler = ReferenceHandler.Preserve,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
            
            string json = JsonSerializer.Serialize(_collection, options);
            File.WriteAllText(filePath, json);
            Console.WriteLine($"Collection successfully saved to {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving to file: {ex.Message}");
            throw;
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
            
            string json = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve
            };
            
            var loadedCollection = JsonSerializer.Deserialize<List<T>>(json, options);
            if (loadedCollection != null)
            {
                _collection = loadedCollection;
                Console.WriteLine($"Collection successfully loaded from {filePath}. Loaded {_collection.Count} items.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading from file: {ex.Message}");
            throw;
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

    public double Area()
    {
        try
        {
            double area = Math.PI * Radius * Radius;
            if (double.IsInfinity(area))
                throw new OverflowException("Area calculation resulted in overflow");
            return area;
        }
        catch (OverflowException ex)
        {
            Console.WriteLine($"Overflow in area calculation: {ex.Message}");
            throw;
        }
    }

    public void Resize(double factor)
    {
        if (factor <= 0)
            throw new ArgumentException("Resize factor must be positive");

        if (double.IsNaN(factor) || double.IsInfinity(factor))
            throw new ArgumentException("Resize factor must be a valid number");

        double newRadius = Radius * factor;
        if (double.IsInfinity(newRadius))
            throw new OverflowException("Resize operation would cause overflow");

        Radius = newRadius;
    }

    public void Move(double dx, double dy)
    {
        X += dx;
        Y += dy;
    }

    public override string ToString()
    {
        return string.Format(CultureInfo.InvariantCulture,
            "Circle: Name='{0}', Radius={1:F2}, Center=({2:F2},{3:F2}), Area={4:F2}",
            Name, Radius, X, Y, Area());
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
        Console.WriteLine("=== ДЕМОНСТРАЦИЯ ОБОБЩЕННОГО КОЛЛЕКЦИОННОГО ТИПА ===\n");

        // 3. Тестирование со стандартными типами данных
        TestWithStandardTypes();
        
        // 4. Тестирование с пользовательским классом Circle
        TestWithCustomClass();

        Console.WriteLine("\n=== КОНЕЦ ДЕМОНСТРАЦИИ ===");
        Console.ReadKey();
    }

    static void TestWithStandardTypes()
    {
        Console.WriteLine("=== ТЕСТИРОВАНИЕ СО СТАНДАРТНЫМИ ТИПАМИ ===\n");

        // Тест с целыми числами
        Console.WriteLine("1. Коллекция целых чисел (обернутых в object):");
        var intCollection = new CollectionType<object>();
        
        try
        {
            intCollection.Add(10);
            intCollection.Add(20);
            intCollection.Add(30);
            intCollection.Add(40);
            intCollection.ViewAll();

            // Поиск четных чисел
            var evenNumbers = intCollection.Find(x => (int)x % 2 == 0);
            Console.WriteLine("Четные числа:");
            foreach (var num in evenNumbers)
            {
                Console.WriteLine($"  {num}");
            }

            // Удаление элемента
            intCollection.Remove(20);
            Console.WriteLine("После удаления 20:");
            intCollection.ViewAll();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        // Тест со строками
        Console.WriteLine("\n2. Коллекция строк:");
        var stringCollection = new CollectionType<string>();
        
        try
        {
            stringCollection.Add("Hello");
            stringCollection.Add("World");
            stringCollection.Add("C#");
            stringCollection.Add("Generics");
            stringCollection.Add("Programming");
            stringCollection.ViewAll();

            // Поиск строк длиннее 3 символов
            var longStrings = stringCollection.Find(s => s.Length > 3);
            Console.WriteLine("Строки длиннее 3 символов:");
            foreach (var str in longStrings)
            {
                Console.WriteLine($"  {str}");
            }

            // Удаление несуществующего элемента
            stringCollection.Remove("Nonexistent");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }

        // Тест с вещественными числами
        Console.WriteLine("\n3. Коллекция вещественных чисел (обернутых в object):");
        var doubleCollection = new CollectionType<object>();
        
        try
        {
            doubleCollection.Add(3.14);
            doubleCollection.Add(2.71);
            doubleCollection.Add(1.41);
            doubleCollection.Add(1.618);
            doubleCollection.ViewAll();

            // Поиск чисел больше 2.0
            var largeNumbers = doubleCollection.Find(x => (double)x > 2.0);
            Console.WriteLine("Числа больше 2.0:");
            foreach (var num in largeNumbers)
            {
                Console.WriteLine($"  {num}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void TestWithCustomClass()
    {
        Console.WriteLine("\n=== ТЕСТИРОВАНИЕ С ПОЛЬЗОВАТЕЛЬСКИМ КЛАССОМ Circle ===");

        var circleCollection = new CollectionType<Circle>();
        
        try
        {
            // Добавление кругов
            Console.WriteLine("\nДобавление кругов в коллекцию:");
            circleCollection.Add(new Circle(5.0, 1, 2, "Большой круг"));
            circleCollection.Add(new Circle(2.5, 3, 4, "Средний круг"));
            circleCollection.Add(new Circle(1.0, 0, 0, "Маленький круг"));
            circleCollection.Add(new Circle(3.0, -1, -2, "Смещенный круг"));
            circleCollection.Add(new Circle(4.2, 5, -3, "Дополнительный круг"));

            // Просмотр всех кругов
            circleCollection.ViewAll();

            // Поиск кругов с площадью больше 10
            Console.WriteLine("\nКруги с площадью больше 10:");
            var largeCircles = circleCollection.Find(c => c.Area() > 10);
            foreach (var circle in largeCircles)
            {
                Console.WriteLine($"  {circle}");
            }

            // Поиск кругов в положительных координатах
            Console.WriteLine("\nКруги в положительных координатах:");
            var positiveCircles = circleCollection.Find(c => c.X >= 0 && c.Y >= 0);
            foreach (var circle in positiveCircles)
            {
                Console.WriteLine($"  {circle}");
            }

            // Удаление круга
            Console.WriteLine("\nУдаление 'Маленький круг':");
            var smallCircle = new Circle(1.0, 0, 0, "Маленький круг");
            circleCollection.Remove(smallCircle);
            circleCollection.ViewAll();

            // Тестирование файловых операций
            TestFileOperations(circleCollection);

            // Тестирование исключений
            TestExceptions();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }

    static void TestFileOperations(CollectionType<Circle> collection)
    {
        Console.WriteLine("\n=== ТЕСТИРОВАНИЕ ФАЙЛОВЫХ ОПЕРАЦИЙ ===");
        
        string filePath = "circles.json";
        
        try
        {
            // Сохранение в файл
            Console.WriteLine("Сохранение коллекции в файл...");
            collection.SaveToFile(filePath);
            
            // Создание новой коллекции и загрузка из файла
            Console.WriteLine("Загрузка коллекции из файла...");
            var loadedCollection = new CollectionType<Circle>();
            loadedCollection.LoadFromFile(filePath);
            
            Console.WriteLine("Загруженная коллекция:");
            loadedCollection.ViewAll();
            
            // Проверка целостности данных
            Console.WriteLine("Проверка целостности данных...");
            if (collection.Count == loadedCollection.Count)
            {
                Console.WriteLine("Целостность данных сохранена: одинаковое количество элементов");
            }
            else
            {
                Console.WriteLine("Ошибка: разное количество элементов после загрузки");
            }
            
            // Очистка
            File.Delete(filePath);
            Console.WriteLine("Временный файл удален");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка файловых операций: {ex.Message}");
        }
    }

    static void TestExceptions()
    {
        Console.WriteLine("\n=== ТЕСТИРОВАНИЕ ИСКЛЮЧЕНИЙ ===");
        
        var collection = new CollectionType<string>();
        
        // Тест добавления null
        Console.WriteLine("1. Тест добавления null:");
        try
        {
            collection.Add(null);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"   Поймано исключение: {ex.Message}");
        }

        // Тест поиска с null predicate
        Console.WriteLine("2. Тест поиска с null predicate:");
        try
        {
            collection.Find(null);
        }
        catch (ArgumentNullException ex)
        {
            Console.WriteLine($"   Поймано исключение: {ex.Message}");
        }

        // Тест загрузки несуществующего файла
        Console.WriteLine("3. Тест загрузки несуществующего файла:");
        try
        {
            collection.LoadFromFile("nonexistent_file.json");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine($"   Поймано исключение: {ex.Message}");
        }

        // Тест с невалидным кругом
        Console.WriteLine("4. Тест с невалидным кругом (отрицательный радиус):");
        var circleCollection = new CollectionType<Circle>();
        try
        {
            circleCollection.Add(new Circle(-5.0));
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"   Поймано исключение: {ex.Message}");
        }

        // Тест обращения к несуществующему индексу
        Console.WriteLine("5. Тест обращения к несуществующему индексу:");
        try
        {
            var item = collection[100];
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"   Поймано исключение: {ex.Message}");
        }
    }
}