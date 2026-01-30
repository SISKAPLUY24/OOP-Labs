//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc2
//{
//    internal class Class3
//    {
//        static void Main()
//        {
//            // Создание пустой и null строк
//            string emptyStr = "";
//            string nullStr = null;

//            Console.WriteLine("Проверка string.IsNullOrEmpty:");
//            Console.WriteLine($"emptyStr: IsNullOrEmpty? {string.IsNullOrEmpty(emptyStr)}"); // true
//            Console.WriteLine($"nullStr: IsNullOrEmpty? {string.IsNullOrEmpty(nullStr)}");   // true

//            // Проверка string.IsNullOrWhiteSpace
//            string whiteSpaceStr = "   ";
//            Console.WriteLine($"whiteSpaceStr: IsNullOrWhiteSpace? {string.IsNullOrWhiteSpace(whiteSpaceStr)}"); // true

//            // Пример безопасной работы с null или пустой строкой
//            string input = null;

//            // Можно безопасно использовать ?? для подстановки значения по умолчанию
//            string safeInput = input ?? "Default value";
//            Console.WriteLine($"\nИспользование ?? для null: {safeInput}");

//            // Проверка длины строки
//            Console.WriteLine($"emptyStr.Length: {emptyStr.Length}"); // 0
//                                                                      // Console.WriteLine(nullStr.Length); // ❌ вызовет исключение NullReferenceException

//            // Соединение строк
//            string result = (nullStr ?? "") + " appended";
//            Console.WriteLine($"Соединение null строки: {result}");
//        }
//    }
//}
