//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc3
//{
//    internal class Class2
//    {
//        static void Main()
//        {
//            // Создание одномерного массива строк
//            string[] words = { "C#", "Java", "Python", "JavaScript", "C++" };

//            Console.WriteLine("Исходный массив строк:");
//            for (int i = 0; i < words.Length; i++)
//            {
//                Console.WriteLine($"[{i}] = {words[i]}");
//            }

//            // Длина массива
//            Console.WriteLine($"\nДлина массива: {words.Length}");

//            // Пользователь задаёт позицию и новое значение
//            Console.Write("\nВведите позицию элемента для изменения: ");
//            int pos = int.Parse(Console.ReadLine());

//            if (pos >= 0 && pos < words.Length)
//            {
//                Console.Write("Введите новое значение: ");
//                string newValue = Console.ReadLine();

//                words[pos] = newValue; // замена элемента

//                Console.WriteLine("\nМассив после изменений:");
//                for (int i = 0; i < words.Length; i++)
//                {
//                    Console.WriteLine($"[{i}] = {words[i]}");
//                }
//            }
//            else
//            {
//                Console.WriteLine("Ошибка: такой позиции нет в массиве!");
//            }
//        }
//    }
//}
