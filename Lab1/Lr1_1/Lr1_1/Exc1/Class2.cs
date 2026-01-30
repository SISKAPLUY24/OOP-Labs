//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1
//{
//    internal class Class2
//    {
//        static void Main()
//        {
//            Console.WriteLine("=== Неявное приведение ===");
//            byte b = 100;
//            int i = b;                   // byte -> int
//            long l = i;                  // int -> long
//            float f = 3.14f;
//            double d = f;                // float -> double
//            char ch = 'A';
//            int ci = ch;                 // char -> int
//            ushort us = 50000;
//            uint ui = us;                // ushort -> uint

//            Console.WriteLine($"byte -> int: {i}");
//            Console.WriteLine($"int -> long: {l}");
//            Console.WriteLine($"float -> double: {d}");
//            Console.WriteLine($"char -> int: {ci}");
//            Console.WriteLine($"ushort -> uint: {ui}");

//            Console.WriteLine("\n=== Явное приведение ===");
//            d = 9.99;
//            i = (int)d;                  // double -> int (отбрасывание дробной части)
//            b = (byte)i;                 // int -> byte (потеря при >255)
//            l = 32767;
//            short s = (short)l;          // long -> short
//            decimal dec = 123.45m;
//            f = (float)dec;              // decimal -> float (потеря точности)
//            i = 66;
//            ch = (char)i;                // int -> char (ASCII код)

//            Console.WriteLine($"double -> int: {i}");
//            Console.WriteLine($"int -> byte: {b}");
//            Console.WriteLine($"long -> short: {s}");
//            Console.WriteLine($"decimal -> float: {f}");
//            Console.WriteLine($"int -> char: {ch}");
//        }

//    }
//}
