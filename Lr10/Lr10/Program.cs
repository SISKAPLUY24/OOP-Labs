using System;
using System.Collections.Generic;
using System.Linq;

public class Airline
{
    public string Destination { get; set; }
    public int FlightNumber { get; set; }
    public string PlaneType { get; set; }
    public TimeSpan DepartureTime { get; set; }
    public DayOfWeek Day { get; set; }

    public Airline(string destination, int flightNumber, string planeType,
                   TimeSpan departureTime, DayOfWeek day)
    {
        if (string.IsNullOrWhiteSpace(destination))
            throw new ArgumentException("Destination cannot be empty");

        if (flightNumber <= 0)
            throw new ArgumentException("Invalid flight number");

        Destination = destination;
        FlightNumber = flightNumber;
        PlaneType = planeType;
        DepartureTime = departureTime;
        Day = day;
    }

    public override string ToString()
    {
        return $"{Destination} | №{FlightNumber} | {PlaneType} | {DepartureTime} | {Day}";
    }
}

internal class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ---------------- ЗАДАНИЕ 1 -----------------

        string[] months =
        {
            "January", "February", "March", "April", "May", "June",
            "July", "August", "September", "October", "November", "December"
        };

        int n = 5;
        Console.WriteLine("1) Месяцы длины n:");
        Console.WriteLine(string.Join(", ", months.Where(m => m.Length == n)));

        string[] summer = { "June", "July", "August" };
        string[] winter = { "December", "January", "February" };

        Console.WriteLine("\n2) Летние и зимние месяцы:");
        Console.WriteLine(string.Join(", ", months.Where(m => summer.Contains(m) || winter.Contains(m))));

        Console.WriteLine("\n3) Месяцы в алфавитном порядке:");
        Console.WriteLine(string.Join(", ", months.OrderBy(m => m)));

        Console.WriteLine("\n4) Месяцы содержащие 'u' и длиной >= 4:");
        Console.WriteLine(string.Join(", ", months.Where(m => m.Contains('u') && m.Length >= 4)));


        // ---------------- ЗАДАНИЕ 2 -----------------

        List<Airline> flights = new List<Airline>
        {
            new Airline("Berlin", 101, "Boeing 737",  new TimeSpan(6,30,0), DayOfWeek.Monday),
            new Airline("Paris", 102, "Airbus A320",   new TimeSpan(14,10,0), DayOfWeek.Wednesday),
            new Airline("London", 103, "Boeing 747",   new TimeSpan(8,20,0), DayOfWeek.Friday),
            new Airline("Berlin", 104, "Boeing 777",   new TimeSpan(9,15,0), DayOfWeek.Monday),
            new Airline("Rome", 105, "Airbus A220",    new TimeSpan(18,50,0), DayOfWeek.Wednesday),
            new Airline("London", 106, "Airbus A320",  new TimeSpan(21,00,0), DayOfWeek.Friday),
            new Airline("Paris", 107, "Boeing 737",    new TimeSpan(7,45,0), DayOfWeek.Monday),
            new Airline("Berlin", 108, "Airbus A330",  new TimeSpan(5,55,0), DayOfWeek.Monday),
            new Airline("Rome", 109, "Boeing 757",     new TimeSpan(12,25,0), DayOfWeek.Friday),
            new Airline("London", 110, "Airbus A350",  new TimeSpan(23,10,0), DayOfWeek.Wednesday)
        };


        // ---------------- ЗАДАНИЕ 3 (вариант 2) -----------------

        Console.WriteLine("\n--- ВАРИАНТ 2 ---");

        // 1) Список рейсов для пункта назначения
        string targetDestination = "Berlin";
        var byDestination = flights.Where(f => f.Destination == targetDestination);

        Console.WriteLine($"\n1) Рейсы в {targetDestination}:");
        foreach (var f in byDestination) Console.WriteLine(f);

        // 2) Количество рейсов в день недели
        DayOfWeek targetDay = DayOfWeek.Monday;
        int countDay = flights.Count(f => f.Day == targetDay);
        Console.WriteLine($"\n2) Количество рейсов в {targetDay}: {countDay}");

        // 3) Самый ранний рейс в понедельник
        var earliestMonday = flights
            .Where(f => f.Day == DayOfWeek.Monday)
            .OrderBy(f => f.DepartureTime)
            .FirstOrDefault();

        Console.WriteLine("\n3) Самый ранний рейс в понедельник:");
        Console.WriteLine(earliestMonday);

        // 4) Последний рейс в среду или пятницу
        var latestWedFri = flights
            .Where(f => f.Day == DayOfWeek.Wednesday || f.Day == DayOfWeek.Friday)
            .OrderByDescending(f => f.DepartureTime)
            .FirstOrDefault();

        Console.WriteLine("\n4) Самый поздний рейс в среду или пятницу:");
        Console.WriteLine(latestWedFri);

        // 5) Упорядочить по времени
        var orderedByTime = flights.OrderBy(f => f.DepartureTime);

        Console.WriteLine("\n5) Рейсы, упорядоченные по времени:");
        foreach (var f in orderedByTime) Console.WriteLine(f);


        // ---------------- ЗАДАНИЕ 4 (сложный запрос) -----------------

        Console.WriteLine("\n--- Сложный запрос (5 операторов) ---");

        var complexQuery =
            flights
            .Where(f => f.Day == DayOfWeek.Monday)              // условие
            .GroupBy(f => f.Destination)                        // группировка
            .Select(g => new { Destination = g.Key, Count = g.Count() }) // проекция
            .OrderByDescending(x => x.Count)                    // сортировка
            .Take(3);                                           // разбиение

        foreach (var item in complexQuery)
            Console.WriteLine($"{item.Destination} — {item.Count} рейса(ов)");

        

        // ---------------- ЗАДАНИЕ 5 (JOIN) -----------------

        Console.WriteLine("\n--- Join (рейсы + терминалы) ---");

        var terminals = new[]
        {
            new { FlightNumber = 101, Terminal = "A" },
            new { FlightNumber = 102, Terminal = "C" },
            new { FlightNumber = 103, Terminal = "A" },
            new { FlightNumber = 106, Terminal = "D" },
            new { FlightNumber = 110, Terminal = "B" }
        };

        var flightWithTerminals =
            flights.Join(
                terminals,
                f => f.FlightNumber,
                t => t.FlightNumber,
                (f, t) => new { f.FlightNumber, f.Destination, t.Terminal }
            );

        foreach (var item in flightWithTerminals)
            Console.WriteLine($"Flight {item.FlightNumber} → {item.Destination}, Terminal {item.Terminal}");

        var res = flights
            .Where(f => f.Day == DayOfWeek.Tuesday || f.Day == DayOfWeek.Friday)
            .OrderByDescending(f => f.Day)
            .FirstOrDefault();
        Console.WriteLine(flights);

    }
}
