//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1
//{
//    internal class Exc6
//    {
//        static void Main()
//        {
//            // Локальная функция с checked
//            void CheckedOverflow()
//            {
//                try
//                {
//                    checked
//                    {
//                        int maxInt = int.MaxValue;
//                        Console.WriteLine($"Максимальное значение int: {maxInt}");
//                        maxInt += 1; // переполнение
//                        Console.WriteLine($"После +1 (checked): {maxInt}");
//                    }
//                }
//                catch (OverflowException ex)
//                {
//                    Console.WriteLine($"CheckedOverflow: Переполнение! {ex.Message}");
//                }
//            }

//            // Локальная функция с unchecked
//            void UncheckedOverflow()
//            {
//                unchecked
//                {
//                    int maxInt = int.MaxValue;
//                    Console.WriteLine($"Максимальное значение int: {maxInt}");
//                    maxInt += 1; // переполнение
//                    Console.WriteLine($"После +1 (unchecked): {maxInt}");
//                }
//            }

//            // Вызов функций
//            CheckedOverflow();
//            Console.WriteLine();
//            UncheckedOverflow();
//        }
//    }
//}
