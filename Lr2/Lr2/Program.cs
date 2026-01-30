using System;
using System.Linq;
using System.Text;

namespace ArrayProject
{
    // ---------- КЛАСС ОДНОМЕРНОГО МАССИВА ----------
    public class OneDimensionalArray
    {
        private int[] array;

        // Вложенный объект Production
        public class Production
        {
            public int Id { get; set; }
            public string OrganizationName { get; set; }

            public Production(int id, string name)
            {
                Id = id;
                OrganizationName = name;
            }

            public override string ToString() =>
                $"Production: ID={Id}, Organization={OrganizationName}";
        }

        // Вложенный класс Developer
        public class Developer
        {
            public string FullName { get; set; }
            public int Id { get; set; }
            public string Department { get; set; }

            public Developer(string fullName, int id, string department)
            {
                FullName = fullName;
                Id = id;
                Department = department;
            }

            public override string ToString() =>
                $"Developer: {FullName}, ID={Id}, Department={Department}";
        }

        // Вложенные объекты
        public Production ProductInfo { get; set; }
        public Developer DeveloperInfo { get; set; }

        // Конструкторы
        public OneDimensionalArray(int size)
        {
            array = new int[size];
        }

        public OneDimensionalArray(int[] values)
        {
            array = values;
        }

        // Индексатор
        public int this[int index]
        {
            get => array[index];
            set => array[index] = value;
        }

        public int Length => array.Length;

        // ---------- Перегрузка операторов ----------

        // - : разность со скалярным значением
        public static OneDimensionalArray operator -(OneDimensionalArray arr, int value)
        {
            int[] result = arr.array.Select(x => x - value).ToArray();
            return new OneDimensionalArray(result);
        }

        // > : проверка на вхождение элемента
        public static bool operator >(OneDimensionalArray arr, int value)
        {
            return arr.array.Contains(value);
        }

        public static bool operator <(OneDimensionalArray arr, int value)
        {
            return !(arr > value);
        }

        // != : проверка на неравенство массивов
        public static bool operator !=(OneDimensionalArray a1, OneDimensionalArray a2)
        {
            if (a1.Length != a2.Length) return true;
            for (int i = 0; i < a1.Length; i++)
                if (a1[i] != a2[i])
                    return true;
            return false;
        }

        public static bool operator ==(OneDimensionalArray a1, OneDimensionalArray a2)
        {
            if (a1.Length != a2.Length) return false;
            for (int i = 0; i < a1.Length; i++)
                if (a1[i] != a2[i])
                    return false;
            return true;
        }

        // + : объединение массивов
        public static OneDimensionalArray operator +(OneDimensionalArray a1, OneDimensionalArray a2)
        {
            int[] result = a1.array.Concat(a2.array).ToArray();
            return new OneDimensionalArray(result);
        }

        // Для корректной работы операторов == и !=
        public override bool Equals(object obj)
        {
            if (obj is OneDimensionalArray other)
                return this == other;
            return false;
        }

        public override int GetHashCode() => array.GetHashCode();

        public override string ToString() => string.Join(", ", array);
    }

    // ---------- СТАТИЧЕСКИЙ КЛАСС ДЛЯ ОПЕРАЦИЙ ----------
    public static class StatisticOperation
    {
        // Сумма элементов
        public static int Sum(OneDimensionalArray arr)
        {
            int sum = 0;
            for (int i = 0; i < arr.Length; i++)
                sum += arr[i];
            return sum;
        }

        // Разница между максимальным и минимальным
        public static int Difference(OneDimensionalArray arr)
        {
            return arr[arr.Length - 1] - arr[0];
        }

        // Подсчет количества элементов
        public static int Count(OneDimensionalArray arr)
        {
            return arr.Length;
        }

        // ---------- МЕТОДЫ-РАСШИРЕНИЯ ----------

        // 1) Удаление гласных из строки
        public static string RemoveVowels(this string str)
        {
            string vowels = "AEIOUYaeiouyАЕЁИОУЫЭЮЯаеёиоуыэюя";
            StringBuilder sb = new StringBuilder();
            foreach (char c in str)
                if (!vowels.Contains(c))
                    sb.Append(c);
            return sb.ToString();
        }

        // 2) Удаление первых пяти элементов массива
        public static OneDimensionalArray RemoveFirstFive(this OneDimensionalArray arr)
        {
            if (arr.Length <= 5)
                return new OneDimensionalArray(Array.Empty<int>());
            int[] newArr = arr.ToArray().Skip(5).ToArray();
            return new OneDimensionalArray(newArr);
        }

        // Вспомогательный метод для доступа к внутреннему массиву
        private static int[] ToArray(this OneDimensionalArray arr)
        {
            int[] copy = new int[arr.Length];
            for (int i = 0; i < arr.Length; i++)
                copy[i] = arr[i];
            return copy;
        }
    }

    // ---------- ПРОГРАММА ТЕСТИРОВАНИЯ ----------
    class Program
    {
        static void Main()
        {
            var arr1 = new OneDimensionalArray(new int[] { 1, 2, 3, 4, 5, 6 });
            var arr2 = new OneDimensionalArray(new int[] { 6, 7, 8 });

            arr1.ProductInfo = new OneDimensionalArray.Production(1, "TechCorp");
            arr1.DeveloperInfo = new OneDimensionalArray.Developer("Иванов И.И.", 101, "R&D");

            Console.WriteLine(arr1.ProductInfo);
            Console.WriteLine(arr1.DeveloperInfo);

            Console.WriteLine("\narr1: " + arr1);
            Console.WriteLine("arr2: " + arr2);

            Console.WriteLine("\narr1 - 2 = " + (arr1 - 2));
            Console.WriteLine("arr1 > 3? " + (arr1 > 3));
            Console.WriteLine("arr1 != arr2? " + (arr1 != arr2));
            Console.WriteLine("arr1 + arr2 = " + (arr1 + arr2));

            Console.WriteLine("\nСумма arr1 = " + StatisticOperation.Sum(arr1));
            Console.WriteLine("Количество элементов arr2 = " + StatisticOperation.Count(arr2));

            Console.WriteLine("\nУдаление первых пяти элементов из arr1:");
            Console.WriteLine(arr1.RemoveFirstFive());

            string test = "Привет, как дела?";
            Console.WriteLine("\nУдаление гласных из строки:");
            Console.WriteLine(test.RemoveVowels());
        }
    }
}
