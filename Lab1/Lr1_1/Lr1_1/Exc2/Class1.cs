//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc2
//{
//    internal class Class1
//    {
//        static void Main()
//        {
//            // Объявление строковых литералов
//            string str1 = "Hello";
//            string str2 = "Hello";
//            string str3 = "World";
//            string str4 = new string("Hello".ToCharArray());

//            // Сравнение содержимого
//            Console.WriteLine($"str1 == str2: {str1 == str2}");       // true
//            Console.WriteLine($"str1 == str3: {str1 == str3}");       // false
//            Console.WriteLine($"str1.Equals(str4): {str1.Equals(str4)}"); // true

//            // Сравнение ссылок
//            Console.WriteLine($"ReferenceEquals(str1, str2): {ReferenceEquals(str1, str2)}"); // true (interning)
//            Console.WriteLine($"ReferenceEquals(str1, str4): {ReferenceEquals(str1, str4)}"); // false (создано new)
//        }
//    }
//}
