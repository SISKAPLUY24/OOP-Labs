//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Lr1_1
//{
//    internal class Class1
//    {
//        static void Main()
//        {
//            // Логический тип (true/false)
//            bool bl = true;

//            // Целые без знака (0..255)
//            byte by = 255;

//            // Целые со знаком (-128..127)
//            sbyte sb = -128;

//            // Символьный тип (UTF-16)
//            char ch = 'Z';

//            // Десятичное число с высокой точностью (128-битное, для финансов)
//            decimal dec = 12345.6789m;

//            // Число с плавающей точкой двойной точности (64-бита)
//            double db = 3.14159265358979;

//            // Число с плавающей точкой одинарной точности (32-бита)
//            float fl = 2.71f;

//            // Целое со знаком (32-бита)
//            int i = -123456;

//            // Целое без знака (32-бита)
//            uint ui = 123456u;

//            //Платформозависимый целый со знаком(IntPtr: 32 или 64 бита)
//            //nint ni = 100;

//            //Платформозависимый целый без знака(UIntPtr: 32 или 64 бита)
//            //nuint nui = 200u;

//            // Целое со знаком (64-бита)
//            long l = -9223372036854775808;

//            // Целое без знака (64-бита)
//            ulong ul = 18446744073709551615;

//            // Целое со знаком (16-битное)
//            short sh = -32768;

//            // Целое без знака (16-битное)
//            ushort ush = 65535;

//            Console.WriteLine("Начальные значения примитивных типов:\n");
//            Console.WriteLine($"bool: {bl}");
//            Console.WriteLine($"byte: {by}");
//            Console.WriteLine($"sbyte: {sb}");
//            Console.WriteLine($"char: {ch}");
//            Console.WriteLine($"decimal: {dec}");
//            Console.WriteLine($"double: {db}");
//            Console.WriteLine($"float: {fl}");
//            Console.WriteLine($"int: {i}");
//            Console.WriteLine($"uint: {ui}");
//            //Console.WriteLine($"nint: {ni}");
//            //Console.WriteLine($"nuint: {nui}");
//            Console.WriteLine($"long: {l}");
//            Console.WriteLine($"ulong: {ul}");
//            Console.WriteLine($"short: {sh}");
//            Console.WriteLine($"ushort: {ush}");

//            Console.WriteLine("\nВведите новые значения:");

//            Console.Write("bool (true/false): ");
//            bl = bool.Parse(Console.ReadLine());

//            Console.Write("byte (0-255): ");
//            by = byte.Parse(Console.ReadLine());

//            Console.Write("sbyte (-128..127): ");
//            sb = sbyte.Parse(Console.ReadLine());

//            Console.Write("char (один символ): ");
//            ch = char.Parse(Console.ReadLine());

//            Console.Write("decimal: ");
//            dec = decimal.Parse(Console.ReadLine());

//            Console.Write("double: ");
//            db = double.Parse(Console.ReadLine());

//            Console.Write("float: ");
//            fl = float.Parse(Console.ReadLine());

//            Console.Write("int: ");
//            i = int.Parse(Console.ReadLine());

//            Console.Write("uint: ");
//            ui = uint.Parse(Console.ReadLine());

//            Console.Write("nint: ");
//            //ni = int.Parse(Console.ReadLine()); // преобразуем в IntPtr

//            //Console.Write("nuint: ");
//            //nui = uint.Parse(Console.ReadLine()); // преобразуем в UIntPtr

//            Console.Write("long: ");
//            l = long.Parse(Console.ReadLine());

//            Console.Write("ulong: ");
//            ul = ulong.Parse(Console.ReadLine());

//            Console.Write("short: ");
//            sh = short.Parse(Console.ReadLine());

//            Console.Write("ushort: ");
//            ush = ushort.Parse(Console.ReadLine());

//            Console.WriteLine("\nВы ввели новые значения:");
//            Console.WriteLine($"bool: {bl}");
//            Console.WriteLine($"byte: {by}");
//            Console.WriteLine($"sbyte: {sb}");
//            Console.WriteLine($"char: {ch}");
//            Console.WriteLine($"decimal: {dec}");
//            Console.WriteLine($"double: {db}");
//            Console.WriteLine($"float: {fl}");
//            Console.WriteLine($"int: {i}");
//            Console.WriteLine($"uint: {ui}");
//            //Console.WriteLine($"nint: {ni}");
//            //Console.WriteLine($"nuint: {nui}");
//            Console.WriteLine($"long: {l}");
//            Console.WriteLine($"ulong: {ul}");
//            Console.WriteLine($"short: {sh}");
//            Console.WriteLine($"ushort: {ush}");
//        }
//    }
//}
