//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc2
//{
//    internal class Class2
//    {
//        static void Main()
//        {
//            // Создание трёх строк
//            string str1 = "Hello";
//            string str2 = "World";
//            string str3 = "CSharpProgramming";

//            Console.WriteLine("Исходные строки:");
//            Console.WriteLine($"str1: {str1}");
//            Console.WriteLine($"str2: {str2}");
//            Console.WriteLine($"str3: {str3}\n");

//            // 1. Сцепление строк
//            string concatenated = str1 + " " + str2;
//            Console.WriteLine($"Сцепление str1 + str2: {concatenated}");

//            // 2. Копирование строки
//            string copyStr = string.Copy(str1); // в .NET Core/5+ можно использовать просто assignment
//            Console.WriteLine($"Копия str1: {copyStr}");

//            // 3. Выделение подстроки
//            string substring = str3.Substring(0, 6); // первые 6 символов
//            Console.WriteLine($"Подстрока str3 (0..5): {substring}");

//            // 4. Разделение строки на слова
//            string sentence = "C# is a powerful language";
//            string[] words = sentence.Split(' ');
//            Console.WriteLine("Разделение предложения на слова:");
//            foreach (var word in words)
//            {
//                Console.WriteLine(word);
//            }

//            // 5. Вставка подстроки в заданную позицию
//            string inserted = str1.Insert(3, "XX"); // вставляем "XX" после 3-го символа
//            Console.WriteLine($"\nВставка 'XX' в str1: {inserted}");

//            // 6. Удаление заданной подстроки
//            string removed = str3.Remove(5, 7); // удалить 7 символов, начиная с индекса 5
//            Console.WriteLine($"Удаление подстроки из str3: {removed}");
//        }
//    }
//}
