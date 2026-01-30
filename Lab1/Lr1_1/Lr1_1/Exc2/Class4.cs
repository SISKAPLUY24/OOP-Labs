//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc2
//{
//    internal class Class4
//    {
//        static void Main()
//        {
//            Console.WriteLine("=== Работа со StringBuilder ===");

//            // Создание строки на основе StringBuilder
//            StringBuilder sb = new StringBuilder("HelloWorld");

//            Console.WriteLine($"Исходная строка: {sb}");

//            // Удаление символов с позиции 5 (5 символов)
//            sb.Remove(5, 5); // удаляем "World"
//            Console.WriteLine($"После удаления: {sb}");

//            // Добавление символов в начало
//            sb.Insert(0, "Start-");
//            Console.WriteLine($"После добавления в начало: {sb}");

//            // Добавление символов в конец
//            sb.Append("-End");
//            Console.WriteLine($"После добавления в конец: {sb}");

//            // Дополнительно: замена символов
//            sb.Replace("Start", "Begin");
//            Console.WriteLine($"После замены 'Start' на 'Begin': {sb}");
//        }
//    }
//}
