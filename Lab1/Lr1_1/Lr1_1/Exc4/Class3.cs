//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc4
//{
//    internal class Class3
//    {
//        static void Main()
//        {
//            // Исходный кортеж
//            var myTuple = (42, "Привет", 'A', "C#", 123456789UL);

//            // 1. Полная распаковка с явными типами
//            (int number, string word, char symbol, string lang, ulong bigNum) = myTuple;
//            Console.WriteLine($"[1] number = {number}, word = {word}, symbol = {symbol}, lang = {lang}, bigNum = {bigNum}");

//            // 2. С использованием var
//            var (a, b, c, d, e) = myTuple;
//            Console.WriteLine($"[2] a = {a}, b = {b}, c = {c}, d = {d}, e = {e}");

//            // 3. С распаковкой в заранее объявленные переменные
//            int x; string y; char z; string w; ulong u;
//            (x, y, z, w, u) = myTuple;
//            Console.WriteLine($"[3] x = {x}, y = {y}, z = {z}, w = {w}, u = {u}");

//            // 4. Использование discard (_)
//            (int id, _, char ch, _, ulong big) = myTuple;
//            Console.WriteLine($"[4] id = {id}, ch = {ch}, big = {big}");
//        }
//    }
//}
