using System;
using System.Collections.Generic;
using System.Linq;

public partial class Airline
{
    // Закрытые поля
    private string _destination;
    private string _flightNumber;
    private string _aircraftType;
    private TimeSpan _departureTime;
    private DayOfWeek[] _daysOfWeek;

    // Поле только для чтения (уникальный ID на основе хэша)
    public readonly int ID;

    // Поле-константа
    private const string COMPANY_NAME = "AeroFlot";

    // Статическое поле для подсчета объектов
    private static int _objectCount = 0;

    // Статическое поле
    private static readonly DateTime _foundationDate;

    // Свойства с get/set
    public string Destination
    {
        get => _destination;
        set => _destination = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Пункт назначения не может быть пустым");
    }

    public string FlightNumber
    {
        get => _flightNumber;
        set => _flightNumber = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Номер рейса не может быть пустым");
    }

    public string AircraftType
    {
        get => _aircraftType;
        set => _aircraftType = !string.IsNullOrWhiteSpace(value) ? value : throw new ArgumentException("Тип самолета не может быть пустым");
    }

    public TimeSpan DepartureTime
    {
        get => _departureTime;
        set => _departureTime = value >= TimeSpan.Zero && value <= TimeSpan.FromHours(24) ? value : throw new ArgumentException("Некорректное время вылета");
    }

    // Свойство с ограниченным set
    public DayOfWeek[] DaysOfWeek
    {
        get => _daysOfWeek;
        private set => _daysOfWeek = value != null && value.Length > 0 ? value : throw new ArgumentException("Должен быть хотя бы один день недели");
    }

    // Статический конструктор
    static Airline()
    {
        _foundationDate = new DateTime(1923, 3, 17);
        Console.WriteLine("Статический конструктор вызван. Дата основания авиакомпании: " + _foundationDate.ToShortDateString());
    }

    // Закрытый конструктор
    private Airline(string destination)
    {
        _destination = destination;
        _flightNumber = "DEFAULT";
        _aircraftType = "Boeing 737";
        _departureTime = new TimeSpan(12, 0, 0);
        _daysOfWeek = new DayOfWeek[] { DayOfWeek.Monday };
        ID = CalculateHashCode();
        _objectCount++;
    }

    // Конструктор без параметров
    public Airline()
    {
        _destination = "Москва";
        _flightNumber = "SU1000";
        _aircraftType = "Airbus A320";
        _departureTime = new TimeSpan(10, 30, 0);
        _daysOfWeek = new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday };
        ID = CalculateHashCode();
        _objectCount++;
    }

    // Конструктор с параметрами по умолчанию
    public Airline(string destination = "Санкт-Петербург", string flightNumber = "SU2000", string aircraftType = "Boeing 777")
    {
        Destination = destination;
        FlightNumber = flightNumber;
        AircraftType = aircraftType;
        _departureTime = new TimeSpan(14, 45, 0);
        _daysOfWeek = new DayOfWeek[] { DayOfWeek.Tuesday, DayOfWeek.Thursday };
        ID = CalculateHashCode();
        _objectCount++;
    }

    // Конструктор со всеми параметрами
    public Airline(string destination, string flightNumber, string aircraftType, TimeSpan departureTime, DayOfWeek[] daysOfWeek)
    {
        Destination = destination;
        FlightNumber = flightNumber;
        AircraftType = aircraftType;
        DepartureTime = departureTime;
        DaysOfWeek = daysOfWeek;
        ID = CalculateHashCode();
        _objectCount++;
    }

    // Метод с ref и out параметрами
    public bool TryChangeDestination(ref string newDestination, out string oldDestination)
    {
        oldDestination = _destination;

        if (!string.IsNullOrWhiteSpace(newDestination))
        {
            _destination = newDestination;
            newDestination = "Изменено: " + newDestination; // изменяем ref параметр
            return true;
        }

        return false;
    }

    // Статический метод
    public static void PrintClassInfo()
    {
        Console.WriteLine($"Информация о классе Airline:");
        Console.WriteLine($"Компания: {COMPANY_NAME}");
        Console.WriteLine($"Дата основания: {_foundationDate.ToShortDateString()}");
        Console.WriteLine($"Создано объектов: {_objectCount}");
    }

    // Метод для расчета хэша (используется для ID)
    private int CalculateHashCode()
    {
        unchecked
        {
            int hash = 17;
            hash = hash * 23 + (_destination?.GetHashCode() ?? 0);
            hash = hash * 23 + (_flightNumber?.GetHashCode() ?? 0);
            hash = hash * 23 + (_aircraftType?.GetHashCode() ?? 0);
            hash = hash * 23 + _departureTime.GetHashCode();
            return Math.Abs(hash);
        }
    }

    // Переопределение методов Object
    public override bool Equals(object obj)
    {
        if (obj is Airline other)
        {
            return _destination == other._destination &&
                   _flightNumber == other._flightNumber &&
                   _aircraftType == other._aircraftType &&
                   _departureTime == other._departureTime &&
                   _daysOfWeek.SequenceEqual(other._daysOfWeek);
        }
        return false;
    }

    public override int GetHashCode()
    {
        return ID;
    }

    public override string ToString()
    {
        return _destination;
    }

    private string RussianDayOfWeek(DayOfWeek day)
    {
        return day switch
        {
            DayOfWeek.Monday => "Пн",
            DayOfWeek.Tuesday => "Вт",
            DayOfWeek.Wednesday => "Ср",
            DayOfWeek.Thursday => "Чт",
            DayOfWeek.Friday => "Пт",
            DayOfWeek.Saturday => "Сб",
            DayOfWeek.Sunday => "Вс",
            _ => "??"
        };
    }

    // Метод для проверки дня недели
    public bool FliesOnDay(DayOfWeek day)
    {
        return _daysOfWeek.Contains(day);
    }

    // Статический метод для вызова закрытого конструктора
    public static Airline CreateFromPrivateConstructor(string destination)
    {
        return new Airline(destination);
    }
}

// Вторая часть partial класса
public partial class Airline
{
    // Дополнительные методы могут быть здесь
    public string GetFlightInfo()
    {
        return $"Рейс {_flightNumber} в {_destination} на {_aircraftType}";
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== СОЗДАНИЕ ОБЪЕКТОВ ===");

        // Создание объектов разными конструкторами
        var flight1 = new Airline(); // конструктор без параметров
        var flight2 = new Airline("Сочи", "SU1234", "Airbus A321"); // конструктор с параметрами по умолчанию
        var flight3 = new Airline(
            "Владивосток",
            "SU5678",
            "Boeing 787",
            new TimeSpan(8, 15, 0),
            new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Friday, DayOfWeek.Sunday }
        ); // конструктор со всеми параметрами

        // Вызов закрытого конструктора через статический метод
        var flight4 = Airline.CreateFromPrivateConstructor("Калининград");

        Console.WriteLine("Созданные рейсы:");
        Console.WriteLine(flight1);
        Console.WriteLine(flight2);
        Console.WriteLine(flight3);
        Console.WriteLine(flight4);

        Console.WriteLine("\n=== РАБОТА СО СВОЙСТВАМИ И МЕТОДАМИ ===");

        // Тестирование свойств
        flight1.Destination = "Екатеринбург";
        Console.WriteLine($"Измененный рейс 1: {flight1}");

        // Тестирование ref и out параметров
        string newDest = "Новосибирск";
        string oldDest;
        bool changed = flight2.TryChangeDestination(ref newDest, out oldDest);
        Console.WriteLine($"Изменение направления: {changed}, старое: {oldDest}, новое: {newDest}");

        // Сравнение объектов
        Console.WriteLine($"flight1.Equals(flight2): {flight1.Equals(flight2)}");
        Console.WriteLine($"flight1.GetHashCode(): {flight1.GetHashCode()}");
        Console.WriteLine($"flight2.GetHashCode(): {flight2.GetHashCode()}");

        // Проверка типа
        Console.WriteLine($"Тип flight1: {flight1.GetType()}");
        Console.WriteLine($"Тип flight2: {flight2.GetType()}");

        // Статический метод
        Airline.PrintClassInfo();

        Console.WriteLine("\n=== МАССИВ ОБЪЕКТОВ И ФИЛЬТРАЦИЯ ===");

        // 3. Создание массива объектов
        Airline[] airlines = new Airline[]
        {
            new Airline("Москва", "SU1001", "Airbus A320", new TimeSpan(9, 0, 0),
                       new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Wednesday, DayOfWeek.Friday }),
            new Airline("Сочи", "SU1002", "Boeing 737", new TimeSpan(12, 30, 0),
                       new DayOfWeek[] { DayOfWeek.Tuesday, DayOfWeek.Thursday, DayOfWeek.Saturday }),
            new Airline("Москва", "SU1003", "Airbus A321", new TimeSpan(15, 45, 0),
                       new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Friday }),
            new Airline("Санкт-Петербург", "SU1004", "Boeing 777", new TimeSpan(18, 20, 0),
                       new DayOfWeek[] { DayOfWeek.Wednesday, DayOfWeek.Sunday }),
            new Airline("Сочи", "SU1005", "Airbus A320", new TimeSpan(21, 10, 0),
                       new DayOfWeek[] { DayOfWeek.Monday, DayOfWeek.Tuesday, DayOfWeek.Wednesday, DayOfWeek.Thursday })
        };

        // a) Список рейсов для заданного пункта назначения
        string targetDestination = "Москва";
        Console.WriteLine($"\nРейсы в {targetDestination}:");
        var flightsToMoscow = airlines.Where(a => a.Destination == targetDestination);
        foreach (var flight in flightsToMoscow)
        {
            Console.WriteLine(flight);
        }

        // b) Список рейсов для заданного дня недели
        DayOfWeek targetDay = DayOfWeek.Monday;
        Console.WriteLine($"\nРейсы по {targetDay}:");
        var flightsOnMonday = airlines.Where(a => a.FliesOnDay(targetDay));
        foreach (var flight in flightsOnMonday)
        {
            Console.WriteLine(flight);
        }

        Console.WriteLine("\n=== АНОНИМНЫЙ ТИП ===");

        // 4. Создание анонимного типа по образцу класса
        var anonymousFlight = new
        {
            Destination = "Красноярск",
            FlightNumber = "SU2001",
            AircraftType = "Airbus A319",
            DepartureTime = new TimeSpan(11, 20, 0),
            Days = new[] { DayOfWeek.Tuesday, DayOfWeek.Thursday }
        };

        Console.WriteLine("Анонимный тип:");
        Console.WriteLine($"Рейс {anonymousFlight.FlightNumber} в {anonymousFlight.Destination}");
        Console.WriteLine($"Самолет: {anonymousFlight.AircraftType}, время: {anonymousFlight.DepartureTime}");
        Console.WriteLine($"Дни: {string.Join(", ", anonymousFlight.Days)}");
        Console.WriteLine($"Тип: {anonymousFlight.GetType()}");
    }
}