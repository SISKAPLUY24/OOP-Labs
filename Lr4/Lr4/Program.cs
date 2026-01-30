using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.IO;

// ---------- ПОЛЬЗОВАТЕЛЬСКИЕ ИСКЛЮЧЕНИЯ ----------

// Базовое пользовательское исключение для UI
public class UIException : Exception
{
    public string ElementId { get; }
    public string Operation { get; }

    public UIException(string message, string elementId = null, string operation = null, Exception innerException = null)
        : base(message, innerException)
    {
        ElementId = elementId;
        Operation = operation;
    }

    public override string ToString()
    {
        return $"UIException: {Message} (Element: {ElementId ?? "N/A"}, Operation: {Operation ?? "N/A"})";
    }
}

// Исключение для неверной инициализации
public class InvalidInitializationException : UIException
{
    public string InvalidParameter { get; }

    public InvalidInitializationException(string message, string invalidParameter, string elementId = null)
        : base(message, elementId, "Initialization", null)
    {
        InvalidParameter = invalidParameter;
    }

    public override string ToString()
    {
        return $"InvalidInitializationException: {Message} (Parameter: {InvalidParameter}, Element: {ElementId ?? "N/A"})";
    }
}

// Исключение для операций с памятью
public class MemoryOperationException : InvalidOperationException
{
    public long RequestedSize { get; }
    public string ResourceType { get; }

    public MemoryOperationException(string message, long requestedSize, string resourceType, Exception innerException = null)
        : base(message, innerException)
    {
        RequestedSize = requestedSize;
        ResourceType = resourceType;
    }

    public override string ToString()
    {
        return $"MemoryOperationException: {Message} (Size: {RequestedSize}, Resource: {ResourceType})";
    }
}

// Исключение для файловых операций
public class FileOperationException : IOException
{
    public string FilePath { get; }
    public string FileOperation { get; }

    public FileOperationException(string message, string filePath, string fileOperation, Exception innerException = null)
        : base(message, innerException)
    {
        FilePath = filePath;
        FileOperation = fileOperation;
    }

    public override string ToString()
    {
        return $"FileOperationException: {Message} (File: {FilePath}, Operation: {FileOperation})";
    }
}

// Исключение для геометрических операций
public class GeometryException : ArithmeticException
{
    public string FigureType { get; }
    public double[] Parameters { get; }

    public GeometryException(string message, string figureType, double[] parameters = null, Exception innerException = null)
        : base(message, innerException)
    {
        FigureType = figureType;
        Parameters = parameters;
    }

    public override string ToString()
    {
        return $"GeometryException: {Message} (Figure: {FigureType}, Parameters: [{string.Join(", ", Parameters ?? new double[0])}])";
    }
}

// ---------- ПЕРЕЧИСЛЕНИЯ И СТРУКТУРЫ ----------

// Перечисление для состояний элементов UI
public enum ElementState
{
    Normal,
    Hover,
    Pressed,
    Disabled,
    Focused
}

// Структура для представления позиции и размера элемента
public struct UIBounds
{
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }

    public UIBounds(double x, double y, double width, double height)
    {
        X = x;
        Y = y;
        Width = width;
        Height = height;
    }

    public double Area => Width * Height;

    public override string ToString()
    {
        return $"Position: ({X:F1}, {Y:F1}), Size: {Width:F1}x{Height:F1}, Area: {Area:F1}";
    }
}

// ---------- ИНТЕРФЕЙСЫ ----------

// Интерфейс для элементов управления
interface IControl
{
    void Show();              // Показать элемент
    void Input(string data);  // Ввести данные (например, команду)
    void Resize(double factor); // Изменить размер
}

// Интерфейс с методом DoClone() — будет также в абстрактном классе
interface ICloneableCustom
{
    bool DoClone(); // Метод клонирования (вариант интерфейсной реализации)
}

// Интерфейс для печати информации (используется классом Printer)
interface IPrintable
{
    string GetPrintableInfo();
}

// ---------- АБСТРАКТНЫЕ КЛАССЫ ----------

// Абстрактный базовый класс с методом DoClone()
abstract class BaseClone
{
    public abstract bool DoClone(); // абстрактная версия метода клонирования
}

// Абстрактный класс для всех геометрических фигур
abstract class GeometricFigure : BaseClone, IPrintable
{
    public string Name { get; protected set; }
    public double X { get; set; }
    public double Y { get; set; }

    protected GeometricFigure(string name, double x = 0, double y = 0)
    {
        Name = name;
        X = x;
        Y = y;
    }

    // Абстрактный метод площади — реализуется в потомках
    public abstract double Area();

    // Виртуальный метод — можно переопределять
    public virtual void Move(double dx, double dy)
    {
        X += dx;
        Y += dy;
    }

    // Абстрактная реализация метода из BaseClone
    public override abstract bool DoClone();

    // Реализация интерфейса печати
    public virtual string GetPrintableInfo()
    {
        return ToString();
    }

    // Каждый наследник обязан переопределить ToString()
    public override abstract string ToString();
}

// ---------- КЛАСС Circle ----------

class Circle : GeometricFigure, ICloneableCustom
{
    public double Radius { get; private set; }

    public Circle(double radius, double x = 0, double y = 0) : base("Circle", x, y)
    {
        // Проверка валидности данных при инициализации
        if (radius <= 0)
            throw new InvalidInitializationException("Radius must be positive", "radius", "Circle");

        if (double.IsNaN(radius) || double.IsInfinity(radius))
            throw new InvalidInitializationException("Radius must be a valid number", "radius", "Circle");

        Radius = radius;
    }

    // Вычисление площади круга
    public override double Area()
    {
        try
        {
            double area = Math.PI * Radius * Radius;

            // Проверка на переполнение
            if (double.IsInfinity(area))
                throw new GeometryException("Area calculation resulted in overflow", "Circle", new[] { Radius });

            return area;
        }
        catch (OverflowException ex)
        {
            throw new GeometryException("Overflow in area calculation", "Circle", new[] { Radius }, ex);
        }
    }

    // Изменение размера (радиуса)
    public void Resize(double factor)
    {
        if (factor <= 0)
            throw new InvalidInitializationException("Resize factor must be positive", "factor", this.Name);

        if (double.IsNaN(factor) || double.IsInfinity(factor))
            throw new InvalidInitializationException("Resize factor must be a valid number", "factor", this.Name);

        double newRadius = Radius * factor;

        // Проверка на переполнение
        if (double.IsInfinity(newRadius))
            throw new MemoryOperationException("Resize operation would cause overflow", (long)newRadius, "Circle radius");

        Radius = newRadius;
    }

    // Реализация метода из BaseClone (абстрактного класса)
    public override bool DoClone()
    {
        // Создаём копию объекта (упрощённо)
        Circle clone = new Circle(this.Radius, this.X, this.Y);
        return true;
    }

    // Явная реализация интерфейсного метода (отличается по смыслу)
    bool ICloneableCustom.DoClone()
    {
        // Проверяем, можно ли "клонировать" (например, если радиус > 0)
        return this.Radius > 0;
    }

    // Переопределяем методы Object
    public override string ToString()
    {
        return string.Format(CultureInfo.InvariantCulture,
            "Type: {0}, Radius: {1:F2}, Center: ({2:F2},{3:F2}), Area: {4:F2}",
            Name, Radius, X, Y, Area());
    }

    public override bool Equals(object obj)
    {
        if (obj is Circle c)
        {
            return Math.Abs(Radius - c.Radius) < 1e-9 &&
                   Math.Abs(X - c.X) < 1e-9 &&
                   Math.Abs(Y - c.Y) < 1e-9;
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
            return hash;
        }
    }

    // Деструктор — просто демонстрация
    ~Circle()
    {
        // Console.WriteLine($"Circle with radius {Radius} destroyed.");
    }
}

// ---------- КЛАСС Rectangle ----------

class Rectangle : GeometricFigure, ICloneableCustom
{
    public double Width { get; private set; }
    public double Height { get; private set; }

    public Rectangle(double width, double height, double x = 0, double y = 0) : base("Rectangle", x, y)
    {
        // Проверка валидности данных при инициализации
        if (width <= 0 || height <= 0)
            throw new InvalidInitializationException("Width and height must be positive",
                $"width={width}, height={height}", "Rectangle");

        if (double.IsNaN(width) || double.IsInfinity(width) ||
            double.IsNaN(height) || double.IsInfinity(height))
            throw new InvalidInitializationException("Dimensions must be valid numbers",
                $"width={width}, height={height}", "Rectangle");

        Width = width;
        Height = height;
    }

    public override double Area()
    {
        try
        {
            double area = Width * Height;

            // Проверка на переполнение
            if (double.IsInfinity(area))
                throw new GeometryException("Area calculation resulted in overflow", "Rectangle", new[] { Width, Height });

            return area;
        }
        catch (OverflowException ex)
        {
            throw new GeometryException("Overflow in area calculation", "Rectangle", new[] { Width, Height }, ex);
        }
    }

    // Метод изменения размера
    public void Resize(double widthFactor, double heightFactor)
    {
        if (widthFactor <= 0 || heightFactor <= 0)
            throw new InvalidInitializationException("Resize factors must be positive",
                $"widthFactor={widthFactor}, heightFactor={heightFactor}", this.Name);

        Width *= widthFactor;
        Height *= heightFactor;
    }

    // Реализация метода из BaseClone
    public override bool DoClone()
    {
        Rectangle clone = new Rectangle(this.Width, this.Height, this.X, this.Y);
        return true;
    }

    // Явная реализация интерфейса (другая логика)
    bool ICloneableCustom.DoClone()
    {
        return this.Area() > 0;
    }

    public override string ToString()
    {
        return string.Format(CultureInfo.InvariantCulture,
            "Type: {0}, Width: {1:F2}, Height: {2:F2}, Pos: ({3:F2},{4:F2}), Area: {5:F2}",
            Name, Width, Height, X, Y, Area());
    }
}

// ---------- КЛАССЫ UI-ЭЛЕМЕНТОВ ----------

// Абстрактный базовый класс для элементов управления
abstract class ControlElement : IControl, IPrintable
{
    public string Id { get; protected set; }
    public GeometricFigure Icon { get; protected set; } // композиция: иконка — фигура
    public UIBounds Bounds { get; set; } // Добавляем структуру для границ

    protected ControlElement(string id, GeometricFigure icon = null)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id), "Element ID cannot be null");
        Icon = icon;
        Bounds = new UIBounds(0, 0, 100, 30); // default size
    }

    public abstract void Show();
    public abstract void Input(string data);
    public abstract void Resize(double factor);

    // Виртуальный метод для получения площади UI элемента
    public virtual double GetUIArea()
    {
        return Bounds.Area;
    }

    // Реализация метода интерфейса печати
    public virtual string GetPrintableInfo()
    {
        string iconInfo = Icon != null ? Icon.ToString() : "No icon";
        return $"Control: {GetType().Name}, Id: {Id}, Bounds: {Bounds}, Icon: [{iconInfo}]";
    }

    public override string ToString() => GetPrintableInfo();
}

// --- Checkbox ---
class Checkbox : ControlElement
{
    public bool Checked { get; private set; }
    public ElementState CurrentState { get; private set; } // Используем перечисление

    public Checkbox(string id, GeometricFigure icon = null) : base(id, icon)
    {
        Checked = false;
        CurrentState = ElementState.Normal;
    }

    public override void Show()
    {
        Console.WriteLine($"{Id}: Checkbox (checked = {Checked}, state = {CurrentState})");
    }

    public override void Input(string data)
    {
        if (string.IsNullOrEmpty(data))
            throw new ArgumentException("Input data cannot be null or empty", nameof(data));

        // Возможные команды
        if (data.Equals("toggle", StringComparison.OrdinalIgnoreCase))
        {
            Checked = !Checked;
            CurrentState = Checked ? ElementState.Pressed : ElementState.Normal;
        }
        else if (data.Equals("check", StringComparison.OrdinalIgnoreCase))
        {
            Checked = true;
            CurrentState = ElementState.Pressed;
        }
        else if (data.Equals("uncheck", StringComparison.OrdinalIgnoreCase))
        {
            Checked = false;
            CurrentState = ElementState.Normal;
        }
        else if (data.Equals("hover", StringComparison.OrdinalIgnoreCase))
        {
            CurrentState = ElementState.Hover;
        }
        else
        {
            throw new UIException($"Unknown command: {data}", Id, "Input");
        }
    }

    public override void Resize(double factor)
    {
        if (factor <= 0)
            throw new InvalidInitializationException("Resize factor must be positive", "factor", Id);

        if (Icon is Circle c)
            c.Resize(factor);
        else if (Icon is Rectangle r)
            r.Resize(factor, factor);

        // Также изменяем границы
        Bounds = new UIBounds(Bounds.X, Bounds.Y, Bounds.Width * factor, Bounds.Height * factor);
    }

    public override string GetPrintableInfo()
    {
        return base.GetPrintableInfo() + $", Checked={Checked}, State={CurrentState}";
    }
}

// --- Radiobutton ---
class Radiobutton : ControlElement
{
    public bool Selected { get; private set; }
    public string Group { get; private set; }
    public ElementState CurrentState { get; private set; } // Используем перечисление

    public Radiobutton(string id, string group, GeometricFigure icon = null) : base(id, icon)
    {
        Group = group ?? throw new ArgumentNullException(nameof(group), "Group cannot be null");
        Selected = false;
        CurrentState = ElementState.Normal;
    }

    public override void Show()
    {
        Console.WriteLine($"{Id}: Radiobutton (group={Group}, selected={Selected}, state = {CurrentState})");
    }

    public override void Input(string data)
    {
        if (string.IsNullOrEmpty(data))
            throw new ArgumentException("Input data cannot be null or empty", nameof(data));

        if (data.Equals("select", StringComparison.OrdinalIgnoreCase))
        {
            Selected = true;
            CurrentState = ElementState.Pressed;
        }
        else if (data.Equals("deselect", StringComparison.OrdinalIgnoreCase))
        {
            Selected = false;
            CurrentState = ElementState.Normal;
        }
        else if (data.Equals("hover", StringComparison.OrdinalIgnoreCase))
        {
            CurrentState = ElementState.Hover;
        }
        else
        {
            throw new UIException($"Unknown command: {data}", Id, "Input");
        }
    }

    public override void Resize(double factor)
    {
        if (factor <= 0)
            throw new InvalidInitializationException("Resize factor must be positive", "factor", Id);

        if (Icon is Circle c)
            c.Resize(factor);
        else if (Icon is Rectangle r)
            r.Resize(factor, factor);

        // Также изменяем границы
        Bounds = new UIBounds(Bounds.X, Bounds.Y, Bounds.Width * factor, Bounds.Height * factor);
    }

    public override string GetPrintableInfo()
    {
        return base.GetPrintableInfo() + $", Group={Group}, Selected={Selected}, State={CurrentState}";
    }
}

// ---------- КЛАСС-КОНТЕЙНЕР UI ----------

class UIContainer
{
    private List<ControlElement> elements;
    private const int MAX_ELEMENTS = 1000; // Максимальное количество элементов

    public UIContainer()
    {
        elements = new List<ControlElement>();
    }

    // Индексатор для доступа к элементам
    public ControlElement this[int index]
    {
        get
        {
            if (index < 0 || index >= elements.Count)
                throw new IndexOutOfRangeException($"Index {index} is out of range. Container has {elements.Count} elements.");
            return elements[index];
        }
        set
        {
            if (index < 0 || index >= elements.Count)
                throw new IndexOutOfRangeException($"Index {index} is out of range. Container has {elements.Count} elements.");

            if (value == null)
                throw new ArgumentNullException(nameof(value), "Cannot set null element");

            elements[index] = value;
        }
    }

    // Метод получения элемента по индексу
    public ControlElement GetElement(int index)
    {
        return this[index];
    }

    // Метод установки элемента по индексу
    public void SetElement(int index, ControlElement element)
    {
        this[index] = element;
    }

    // Добавление элемента
    public void AddElement(ControlElement element)
    {
        if (element == null)
            throw new ArgumentNullException(nameof(element), "Cannot add null element");

        // Проверка на максимальное количество элементов
        if (elements.Count >= MAX_ELEMENTS)
            throw new MemoryOperationException($"Cannot add more than {MAX_ELEMENTS} elements",
                MAX_ELEMENTS, "UI Container");

        elements.Add(element);
    }

    // Удаление элемента по индексу
    public void RemoveElement(int index)
    {
        if (index < 0 || index >= elements.Count)
            throw new IndexOutOfRangeException($"Index {index} is out of range. Container has {elements.Count} elements.");

        elements.RemoveAt(index);
    }

    // Удаление элемента по ссылке
    public bool RemoveElement(ControlElement element)
    {
        return elements.Remove(element);
    }

    // Получение количества элементов
    public int Count => elements.Count;

    // Вывод всех элементов на консоль
    public void PrintAllElements()
    {
        Console.WriteLine("=== ALL UI ELEMENTS ===");
        for (int i = 0; i < elements.Count; i++)
        {
            Console.WriteLine($"[{i}] {elements[i].GetPrintableInfo()}");
        }
        Console.WriteLine($"Total elements: {elements.Count}");
    }

    // Метод для получения всех элементов определенного типа
    public List<T> GetElementsOfType<T>() where T : ControlElement
    {
        return elements.OfType<T>().ToList();
    }

    // Метод для получения всех элементов
    public List<ControlElement> GetAllElements()
    {
        return new List<ControlElement>(elements);
    }
}

// ---------- КЛАСС-КОНТРОЛЛЕР ----------

class UIController
{
    private UIContainer container;

    public UIController(UIContainer uiContainer)
    {
        container = uiContainer ?? throw new ArgumentNullException(nameof(uiContainer));
    }

    // Метод с использованием Assert
    public void ValidateContainerState()
    {
        // Assert проверяет условие и, если оно ложно, выводит сообщение и прерывает выполнение
        // В Debug mode программа остановится, в Release mode Assert игнорируется
        System.Diagnostics.Debug.Assert(container != null, "Container should not be null");
        System.Diagnostics.Debug.Assert(container.Count >= 0, "Container count should not be negative");

        // Проверка инварианта: площадь не может быть отрицательной
        double totalArea = CalculateTotalUIArea();
        System.Diagnostics.Debug.Assert(totalArea >= 0, "Total UI area should not be negative");

        Console.WriteLine($"Container state validation passed. Total area: {totalArea:F2}");
    }

    // Запрос 1: Вывести список всех кнопок
    public void PrintAllButtons()
    {
        var buttons = container.GetElementsOfType<Button>();
        Console.WriteLine("=== ALL BUTTONS ===");
        foreach (var button in buttons)
        {
            Console.WriteLine(button.GetPrintableInfo());
        }
        Console.WriteLine($"Total buttons: {buttons.Count}");
    }

    // Запрос 2: Подсчитать общее количество элементов на UI
    public int GetTotalElementCount()
    {
        return container.Count;
    }

    // Запрос 3: Найти площадь занимаемую всеми элементами
    public double CalculateTotalUIArea()
    {
        double totalArea = 0;
        var allElements = container.GetAllElements();

        foreach (var element in allElements)
        {
            totalArea += element.GetUIArea();
        }

        return totalArea;
    }

    // Дополнительный метод: получить статистику по типам элементов
    public void PrintElementStatistics()
    {
        var buttons = container.GetElementsOfType<Button>().Count;
        var checkboxes = container.GetElementsOfType<Checkbox>().Count;
        var radiobuttons = container.GetElementsOfType<Radiobutton>().Count;

        Console.WriteLine("=== ELEMENT STATISTICS ===");
        Console.WriteLine($"Buttons: {buttons}");
        Console.WriteLine($"Checkboxes: {checkboxes}");
        Console.WriteLine($"Radiobuttons: {radiobuttons}");
        Console.WriteLine($"Total: {buttons + checkboxes + radiobuttons}");
    }
}

// ---------- КЛАСС Printer ----------

// Класс Printer с полиморфным методом IAmPrinting()
class Printer
{
    public void IAmPrinting(IPrintable printable)
    {
        if (printable == null)
        {
            Console.WriteLine("Printer: null reference");
            return;
        }

        // Определяем тип с помощью is/as
        if (printable is GeometricFigure gf)
        {
            Console.WriteLine("Printer: object is GeometricFigure or derived");
            Console.WriteLine(gf.ToString());
        }
        else if (printable is ControlElement ce)
        {
            Console.WriteLine("Printer: object is ControlElement or derived");
            Console.WriteLine(ce.ToString());
        }
        else
        {
            Console.WriteLine("Printer: unknown IPrintable type");
            Console.WriteLine(printable.GetPrintableInfo());
        }
    }
}

// ---------- MAIN ПРОГРАММА ----------

class Program
{
    // Метод, демонстрирующий проброс исключения выше по стеку
    static void DemonstrateExceptionPropagation(UIContainer container)
    {
        try
        {
            Console.WriteLine("=== Демонстрация проброса исключения ===");

            // Генерируем исключение
            if (container.Count == 0)
            {
                throw new UIException("Container is empty", null, "validation");
            }

            // Доступ к несуществующему элементу
            var element = container[container.Count + 10]; // Это вызовет IndexOutOfRangeException

        }
        catch (IndexOutOfRangeException ex)
        {
            Console.WriteLine($"Поймано IndexOutOfRangeException: {ex.Message}");
            Console.WriteLine("Пробрасываем исключение выше...");

            // Проброс исключения с дополнительной информацией
            throw new UIException("Invalid element access", null, "element retrieval", ex);
        }
    }

    // Метод для работы с файлами (демонстрация файловых исключений)
    static void DemonstrateFileOperations()
    {
        try
        {
            string invalidPath = "C:\\nonexistent\\path\\file.txt";

            // Попытка чтения несуществующего файла
            string content = File.ReadAllText(invalidPath);
        }
        catch (DirectoryNotFoundException ex)
        {
            throw new FileOperationException("Directory not found", "C:\\nonexistent\\path\\file.txt", "read", ex);
        }
        catch (FileNotFoundException ex)
        {
            throw new FileOperationException("File not found", "C:\\nonexistent\\path\\file.txt", "read", ex);
        }
    }

    // Метод для демонстрации деления на ноль
    static double DemonstrateDivisionByZero(double numerator, double denominator)
    {
        if (denominator == 0)
        {
            throw new DivideByZeroException($"Division by zero: {numerator} / {denominator}");
        }
        return numerator / denominator;
    }

    // Метод для демонстрации работы с null ссылками
    static void DemonstrateNullReference()
    {
        ControlElement nullElement = null;

        // Это вызовет NullReferenceException
        nullElement.Show();
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=== ВАРИАНТ 2: Геометрические фигуры и элементы управления ===\n");
        Console.WriteLine("=== ДЕМОНСТРАЦИЯ ОБРАБОТКИ ИСКЛЮЧЕНИЙ ===\n");

        try
        {
            // Блок try для демонстрации различных исключений
            try
            {
                // --- 1. Исключение при инициализации (неверные данные) ---
                Console.WriteLine("1. Тест: Исключение при инициализации с неверными данными");
                try
                {
                    Circle invalidCircle = new Circle(-5.0); // Отрицательный радиус
                }
                catch (InvalidInitializationException ex)
                {
                    Console.WriteLine($"Поймано: {ex}");
                    Console.WriteLine($"Диагностика: {ex.InvalidParameter}\n");
                }

                // --- 2. Исключение при работе с памятью ---
                Console.WriteLine("2. Тест: Исключение при работе с памятью");
                try
                {
                    UIContainer largeContainer = new UIContainer();
                    // Симуляция переполнения (в реальности нужно больше элементов)
                    for (int i = 0; i < 1001; i++)
                    {
                        largeContainer.AddElement(new Button($"btn{i}", "Test"));
                    }
                }
                catch (MemoryOperationException ex)
                {
                    Console.WriteLine($"Поймано: {ex}");
                    Console.WriteLine($"Диагностика: Requested size = {ex.RequestedSize}\n");
                }

                // --- 3. Исключение деления на ноль ---
                Console.WriteLine("3. Тест: Деление на ноль");
                try
                {
                    double result = DemonstrateDivisionByZero(10, 0);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine($"Поймано: {ex.Message}");
                    Console.WriteLine($"Тип: {ex.GetType().Name}\n");
                }

                // --- 4. Исключение неверного индекса ---
                Console.WriteLine("4. Тест: Неверный индекс");
                UIContainer testContainer = new UIContainer();
                testContainer.AddElement(new Button("test1", "Test"));

                try
                {
                    var element = testContainer[10]; // Несуществующий индекс
                }
                catch (IndexOutOfRangeException ex)
                {
                    Console.WriteLine($"Поймано: {ex.Message}");
                    Console.WriteLine($"Место: {ex.StackTrace?.Split('\n')[0]}\n");
                }

                // --- 5. Исключение файловой операции ---
                Console.WriteLine("5. Тест: Файловая операция");
                try
                {
                    DemonstrateFileOperations();
                }
                catch (FileOperationException ex)
                {
                    Console.WriteLine($"Поймано: {ex}");
                    Console.WriteLine($"Файл: {ex.FilePath}, Операция: {ex.FileOperation}\n");
                }

                // --- 6. Демонстрация Assert ---
                Console.WriteLine("6. Тест: Использование Assert");
                UIContainer containerForAssert = new UIContainer();
                containerForAssert.AddElement(new Button("assertBtn", "Test"));
                UIController controllerForAssert = new UIController(containerForAssert);

                controllerForAssert.ValidateContainerState();
                Console.WriteLine("Assert проверки пройдены успешно\n");

                // --- 7. Многоразовая обработка одного исключения ---
                Console.WriteLine("7. Тест: Многоразовая обработка исключения");
                try
                {
                    try
                    {
                        // Внутренний блок - генерируем исключение
                        Rectangle rect = new Rectangle(0, 10); // Неверная ширина
                    }
                    catch (InvalidInitializationException innerEx)
                    {
                        Console.WriteLine($"Внутренний обработчик: {innerEx.Message}");
                        // Пробрасываем исключение дальше
                        throw new GeometryException("Geometry validation failed", "Rectangle", null, innerEx);
                    }
                }
                catch (GeometryException outerEx)
                {
                    Console.WriteLine($"Внешний обработчик: {outerEx.Message}");
                    if (outerEx.InnerException != null)
                    {
                        Console.WriteLine($"Вложенное исключение: {outerEx.InnerException.Message}");
                    }
                    Console.WriteLine();
                }

                // --- 8. Демонстрация проброса исключения выше ---
                Console.WriteLine("8. Тест: Проброс исключения выше по стеку");
                DemonstrateExceptionPropagation(testContainer);

            }
            catch (UIException ex)
            {
                Console.WriteLine($"Обработка UIException в основном блоке: {ex}");
                if (ex.InnerException != null)
                {
                    Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
                }
            }

            // --- Нормальное выполнение программы (если не было критических исключений) ---
            Console.WriteLine("\n=== НОРМАЛЬНОЕ ВЫПОЛНЕНИЕ ПРОГРАММЫ ===\n");

            // Создаем валидные объекты и демонстрируем работу
            Circle validCircle = new Circle(5.0, 1.0, 2.0);
            Rectangle validRect = new Rectangle(4.0, 3.0);

            Console.WriteLine("Валидные объекты созданы успешно:");
            Console.WriteLine(validCircle);
            Console.WriteLine(validRect);
            Console.WriteLine();

            // Демонстрация работы UI контейнера
            UIContainer uiContainer = new UIContainer();
            uiContainer.AddElement(new Button("okBtn", "OK", validCircle));
            uiContainer.AddElement(new Checkbox("testCb", validRect));

            Console.WriteLine("UI контейнер создан успешно:");
            uiContainer.PrintAllElements();

            // --- Демонстрация различных реализаций DoClone ---
            Console.WriteLine("\n=== ДЕМОНСТРАЦИЯ РАЗНЫХ РЕАЛИЗАЦИЙ DoClone ===");
            Console.WriteLine("Circle.DoClone() (abstract): " + validCircle.DoClone());
            Console.WriteLine("Circle.ICloneableCustom.DoClone() (explicit): " + ((ICloneableCustom)validCircle).DoClone());
            Console.WriteLine("Rectangle.DoClone() (abstract): " + validRect.DoClone());
            Console.WriteLine("Rectangle.ICloneableCustom.DoClone() (explicit): " + ((ICloneableCustom)validRect).DoClone());
            Console.WriteLine();

            // --- Демонстрация работы через интерфейсы ---
            Console.WriteLine("--- Работа через интерфейсы ---");
            List<IControl> controls = new List<IControl> {
                new Checkbox("interfaceTest"),
                new Button("interfaceBtn", "Test")
            };

            foreach (var control in controls)
            {
                control.Show();
                try
                {
                    control.Input("toggle");
                }
                catch (UIException ex)
                {
                    Console.WriteLine($"Ошибка ввода: {ex.Message}");
                }
            }

        }
        catch (Exception ex)
        {
            // Универсальный обработчик - ловит все исключения
            Console.WriteLine("\n=== УНИВЕРСАЛЬНЫЙ ОБРАБОТЧИК ===");
            Console.WriteLine($"Критическая ошибка: {ex.GetType().Name}");
            Console.WriteLine($"Сообщение: {ex.Message}");
            Console.WriteLine($"Стек вызовов: {ex.StackTrace}");

            if (ex.InnerException != null)
            {
                Console.WriteLine($"Внутреннее исключение: {ex.InnerException.Message}");
            }
        }
        finally
        {
            // Блок finally выполняется всегда
            Console.WriteLine("\n=== БЛОК FINALLY ===");
            Console.WriteLine("Этот блок выполняется ВСЕГДА, независимо от исключений");
            Console.WriteLine("Очистка ресурсов, закрытие соединений и т.д.");

            // Симуляция очистки ресурсов
            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("Ресурсы очищены");
        }

        Console.WriteLine("\n=== Конец программы ===");
        Console.ReadKey();
    }
}