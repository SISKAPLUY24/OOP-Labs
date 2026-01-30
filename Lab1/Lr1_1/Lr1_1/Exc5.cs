//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1
//{
//    internal class Exc5
//    {
//        static void Main()
//        {
//            int[] numbers = { 5, 12, -3, 7, 25 };
//            string text = "Привет";

//            // Локальная функция
//            (int max, int min, int sum, char firstChar) AnalyzeArrayAndString(int[] arr, string str)
//            {
//                int max = int.MinValue;
//                int min = int.MaxValue;
//                int sum = 0;

//                foreach (int num in arr)
//                {
//                    if (num > max) max = num;
//                    if (num < min) min = num;
//                    sum += num;
//                }

//                char firstChar = string.IsNullOrEmpty(str) ? '_' : str[0];

//                return (max, min, sum, firstChar);
//            }

//            // Вызов локальной функции
//            var result = AnalyzeArrayAndString(numbers, text);

//            // Вывод кортежа целиком
//            Console.WriteLine($"Результат: {result}");
//        }
//    }
//}
