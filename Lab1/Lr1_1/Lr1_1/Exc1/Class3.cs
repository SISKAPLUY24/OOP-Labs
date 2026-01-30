//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1
//{
//    internal class Class3
//    {
//        static void Main()
//        {
//            Console.WriteLine("=== Упаковка и распаковка ===");

//            // Значимые типы
//            int i = 123;
//            double d = 45.67;
//            bool b = true;
//            char c = 'A';
//            decimal dec = 99.99m;

//            // Упаковка (boxing) — помещаем в object
//            object obj1 = i;     // int -> object
//            object obj2 = d;     // double -> object
//            object obj3 = b;     // bool -> object
//            object obj4 = c;     // char -> object
//            object obj5 = dec;   // decimal -> object

//            Console.WriteLine("Упакованные значения:");
//            Console.WriteLine($"obj1: {obj1}, obj2: {obj2}, obj3: {obj3}, obj4: {obj4}, obj5: {obj5}");

//            // Распаковка (unboxing) — обратно в value type
//            int i2 = (int)obj1;
//            double d2 = (double)obj2;
//            bool b2 = (bool)obj3;
//            char c2 = (char)obj4;
//            decimal dec2 = (decimal)obj5;

//            Console.WriteLine("\nРаспакованные значения:");
//            Console.WriteLine($"int: {i2}, double: {d2}, bool: {b2}, char: {c2}, decimal: {dec2}");
//        }
//}
//}
