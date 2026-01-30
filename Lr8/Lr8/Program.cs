using System;
using System.Text;
using System.Linq;

// Задание 1: Моделирование с делегатами и событиями

// Базовый класс для всех объектов
public abstract class GameObject
{
    public string Name { get; set; }
    public float PositionX { get; set; }
    public float PositionY { get; set; }
    public float Scale { get; set; } = 1.0f;

    public override string ToString()
    {
        return $"{Name}: Pos({PositionX:F1}, {PositionY:F1}), Scale: {Scale:F1}";
    }
}

// Класс Пользователь с событиями
public class User
{
    public string Name { get; set; }

    // Событие перемещения
    public event Action<GameObject, float, float> OnMove;

    // Событие сжатия
    public event Action<GameObject, float> OnCompress;

    public User(string name)
    {
        Name = name;
    }

    // Метод для вызова события перемещения
    public void MoveObject(GameObject obj, float deltaX, float deltaY)
    {
        Console.WriteLine($"\n{Name} перемещает объект {obj.Name} на ({deltaX}, {deltaY})");
        OnMove?.Invoke(obj, deltaX, deltaY);
    }

    // Метод для вызова события сжатия
    public void CompressObject(GameObject obj, float compressionRatio)
    {
        Console.WriteLine($"\n{Name} сжимает объект {obj.Name} с коэффициентом {compressionRatio}");
        OnCompress?.Invoke(obj, compressionRatio);
    }
}

// Конкретные типы объектов
public class Image : GameObject
{
    public Image(string name)
    {
        Name = name;
    }
}

public class Document : GameObject
{
    public Document(string name)
    {
        Name = name;
    }
}

public class Video : GameObject
{
    public Video(string name)
    {
        Name = name;
    }
}

// Задание 2: Обработка строк с использованием стандартных делегатов
public static class StringProcessor
{
    // Определяем стандартные делегаты для обработки строк
    public static Func<string, string> RemovePunctuation = input =>
    {
        var result = new StringBuilder();
        foreach (char c in input)
        {
            if (!char.IsPunctuation(c))
            {
                result.Append(c);
            }
        }
        return result.ToString();
    };

    public static Func<string, string> AddBorder = input =>
    {
        return $"=== {input} ===";
    };

    public static Func<string, string> ToUpperCase = input =>
    {
        return input.ToUpper();
    };

    public static Func<string, string> RemoveExtraSpaces = input =>
    {
        return string.Join(" ", input.Split(new char[] { ' ' },
            StringSplitOptions.RemoveEmptyEntries));
    };

    public static Func<string, string> ReverseWords = input =>
    {
        string[] words = input.Split(' ');
        Array.Reverse(words);
        return string.Join(" ", words);
    };

    // Action для операций с побочными эффектами (например, логирование)
    public static Action<string> LogProcessing = input =>
    {
        Console.WriteLine($"[LOG] Обрабатывается строка: '{input}'");
    };

    // Predicate для проверки условий
    public static Predicate<string> HasPunctuation = input =>
    {
        return input.Any(char.IsPunctuation);
    };

    public static Predicate<string> HasMultipleSpaces = input =>
    {
        return input.Contains("  ");
    };

    // Метод для создания цепочки обработки
    public static Func<string, string> CreateProcessingPipeline(params Func<string, string>[] processors)
    {
        return input =>
        {
            string result = input;
            foreach (var processor in processors)
            {
                result = processor(result);
            }
            return result;
        };
    }

    // Метод для обработки с условием
    public static Func<string, string> ConditionalProcess(
        Predicate<string> condition,
        Func<string, string> processor)
    {
        return input =>
        {
            if (condition(input))
            {
                return processor(input);
            }
            return input;
        };
    }

    // Action для демонстрации побочных эффектов
    public static Action<string, string> ShowTransformation = (before, after) =>
    {
        Console.WriteLine($"Преобразование: '{before}' -> '{after}'");
    };
}

class Program
{
    static void Main()
    {
        Console.WriteLine("=== ЗАДАНИЕ 1: МОДЕЛИРОВАНИЕ С СОБЫТИЯМИ ===\n");

        // Создаем пользователя
        User user = new User("Администратор");

        // Создаем объекты разных типов
        Image image1 = new Image("Изображение 1") { PositionX = 10, PositionY = 20, Scale = 1.0f };
        Image image2 = new Image("Изображение 2") { PositionX = 30, PositionY = 40, Scale = 1.5f };
        Document doc1 = new Document("Документ 1") { PositionX = 50, PositionY = 60, Scale = 2.0f };
        Video video1 = new Video("Видео 1") { PositionX = 70, PositionY = 80, Scale = 0.8f };

        // Подписываем объекты на события
        // Image1 подписан только на перемещение
        user.OnMove += (obj, dx, dy) =>
        {
            if (obj == image1)
            {
                obj.PositionX += dx;
                obj.PositionY += dy;
                Console.WriteLine($"{obj.Name} перемещен");
            }
        };

        // Image2 подписан на оба события
        user.OnMove += (obj, dx, dy) =>
        {
            if (obj == image2)
            {
                obj.PositionX += dx;
                obj.PositionY += dy;
                Console.WriteLine($"{obj.Name} перемещен");
            }
        };

        user.OnCompress += (obj, ratio) =>
        {
            if (obj == image2)
            {
                obj.Scale *= ratio;
                Console.WriteLine($"{obj.Name} сжат");
            }
        };

        // Document1 подписан только на сжатие
        user.OnCompress += (obj, ratio) =>
        {
            if (obj == doc1)
            {
                obj.Scale *= ratio;
                Console.WriteLine($"{obj.Name} сжат");
            }
        };

        // Video1 не подписан ни на какие события

        // Выводим начальное состояние
        Console.WriteLine("Начальное состояние объектов:");
        Console.WriteLine(image1);
        Console.WriteLine(image2);
        Console.WriteLine(doc1);
        Console.WriteLine(video1);

        // Вызываем события
        user.MoveObject(image1, 5, -3);    // Только image1 среагирует
        user.MoveObject(image2, 10, 15);   // Только image2 среагирует
        user.CompressObject(image2, 0.5f); // image2 среагирует
        user.CompressObject(doc1, 0.7f);   // doc1 среагирует
        user.MoveObject(video1, 2, 2);     // Никто не среагирует

        // Выводим конечное состояние
        Console.WriteLine("\nКонечное состояние объектов:");
        Console.WriteLine(image1);
        Console.WriteLine(image2);
        Console.WriteLine(doc1);
        Console.WriteLine(video1);

        Console.WriteLine("\n=== ЗАДАНИЕ 2: ОБРАБОТКА СТРОК С ДЕЛЕГАТАМИ ===\n");

        string testString = "  Hello,  world! This  is  a  test...  ";

        Console.WriteLine($"Исходная строка: '{testString}'");

        // 1. Использование отдельных делегатов Func
        StringProcessor.LogProcessing(testString);

        string processedString = testString;

        // Проверка условий с помощью Predicate
        if (StringProcessor.HasPunctuation(processedString))
        {
            string before = processedString;
            processedString = StringProcessor.RemovePunctuation(processedString);
            StringProcessor.ShowTransformation(before, processedString);
        }

        if (StringProcessor.HasMultipleSpaces(processedString))
        {
            string before = processedString;
            processedString = StringProcessor.RemoveExtraSpaces(processedString);
            StringProcessor.ShowTransformation(before, processedString);
        }

        // 2. Создание цепочки обработки с помощью делегатов
        var pipeline = StringProcessor.CreateProcessingPipeline(
            StringProcessor.ToUpperCase,
            StringProcessor.ReverseWords,
            StringProcessor.AddBorder
        );

        string result = pipeline(processedString);
        Console.WriteLine($"\nРезультат цепочки обработки: {result}");

        // 3. Использование условной обработки с Predicate и Func
        var conditionalProcessor = StringProcessor.ConditionalProcess(
            s => s.Length > 10,
            s => s.Substring(0, 10) + "..."
        );

        string shortResult = conditionalProcessor("Очень длинная строка для примера");
        Console.WriteLine($"Условная обработка: {shortResult}");

        // 4. Демонстрация Action для побочных эффектов
        Action<string> multiAction = str =>
        {
            StringProcessor.LogProcessing(str);
            Console.WriteLine($"Длина строки: {str.Length}");
            Console.WriteLine($"Первый символ: {str[0]}");
        };

        Console.WriteLine("\nМножественные действия:");
        multiAction("Пример строки");

        // 5. Оригинальный способ с цепочкой делегатов (для совместимости)
        Console.WriteLine("\n--- Оригинальная цепочка обработки ---");
        Func<string, string> processingPipeline2 = null;

        // Добавляем методы обработки в pipeline
        processingPipeline2 += StringProcessor.RemovePunctuation;
        processingPipeline2 += StringProcessor.RemoveExtraSpaces;
        processingPipeline2 += StringProcessor.ToUpperCase;
        processingPipeline2 += StringProcessor.ReverseWords;
        processingPipeline2 += StringProcessor.AddBorder;

        // Применяем всю цепочку обработки
        string result2 = testString;
        foreach (Func<string, string> processor in processingPipeline2.GetInvocationList())
        {
            result2 = processor(result2);
            Console.WriteLine($"После {processor.Method.Name}: '{result2}'");
        }

        Console.WriteLine($"\nФинальный результат: {result2}");

        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}