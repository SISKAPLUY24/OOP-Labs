//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc3
//{
//    internal class Class3
//    {
//        static void Main()
//        {
//            // Создаем ступенчатый массив из 3-х строк
//            double[][] jaggedArray = new double[3][];
//            jaggedArray[0] = new double[2]; // 2 элемента
//            jaggedArray[1] = new double[3]; // 3 элемента
//            jaggedArray[2] = new double[4]; // 4 элемента

//            Console.WriteLine("Введите значения массива:");

//            // Ввод значений с консоли
//            for (int i = 0; i < jaggedArray.Length; i++)
//            {
//                for (int j = 0; j < jaggedArray[i].Length; j++)
//                {
//                    Console.Write($"Элемент [{i}][{j}]: ");
//                    jaggedArray[i][j] = double.Parse(Console.ReadLine());
//                }
//            }

//            // Вывод массива
//            Console.WriteLine("\nСтупенчатый массив:");
//            for (int i = 0; i < jaggedArray.Length; i++)
//            {
//                for (int j = 0; j < jaggedArray[i].Length; j++)
//                {
//                    Console.Write($"{jaggedArray[i][j],6}"); // форматированный вывод
//                }
//                Console.WriteLine();
//            }
//        }
//    }
//}
