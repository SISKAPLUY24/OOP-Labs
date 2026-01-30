//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1.Exc3
//{
//    internal class Class1
//    {
//        static void Main()
//        {
//            // Создание двумерного массива 3x4
//            int[,] matrix = {
//            { 1, 2, 3, 4 },
//            { 5, 6, 7, 8 },
//            { 9, 10, 11, 12 }
//        };

//            Console.WriteLine("Матрица:");

//            // Получаем количество строк и столбцов
//            int rows = matrix.GetLength(0);
//            int cols = matrix.GetLength(1);

//            // Вывод матрицы
//            for (int i = 0; i < rows; i++)
//            {
//                for (int j = 0; j < cols; j++)
//                {
//                    Console.Write($"{matrix[i, j],4}"); // {,4} — форматирование с выравниванием
//                }
//                Console.WriteLine();
//            }
//        }
//    }
//}
