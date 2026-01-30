//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1
//{
//    internal class Class5
//    {
//        static void Main()
//        {
//            Console.WriteLine("=== Nullable переменные ===");

//            int? a = null;          // может быть null
//            int? b = 10;            // или значением int

//            Console.WriteLine($"a: {a}");
//            Console.WriteLine($"b: {b}");

//            // Проверка на null
//            if (a.HasValue)
//                Console.WriteLine($"a имеет значение: {a.Value}");
//            else
//                Console.WriteLine("a = null");

//            if (b.HasValue)
//                Console.WriteLine($"b имеет значение: {b.Value}");
//            else
//                Console.WriteLine("b = null");

//            // Использование оператора ??
//            int result = a ?? -1;   // если a = null, то подставим -1
//            Console.WriteLine($"a ?? -1 = {result}");

//            // Nullable в арифметике
//            int? c = a + b; // null + 10 = null
//            Console.WriteLine($"c = a + b = {c}");

//            // Присвоение значения
//            a = 42;
//            Console.WriteLine($"Теперь a = {a}");
//        }
    
//}
//}
