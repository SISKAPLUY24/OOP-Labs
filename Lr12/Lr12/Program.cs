using System;
using System.IO;
using System.Linq;
using System.IO.Compression;

//////////////////////////////
//      КЛАСС BNRLog
//////////////////////////////
public class BNRLog
{
    private readonly string logFile = "bnrlogfile.txt";

    public BNRLog()
    {
        if (!File.Exists(logFile))
            File.Create(logFile).Close();
    }

    public void WriteLog(string action, string detail)
    {
        try
        {
            using (StreamWriter sw = new StreamWriter(logFile, true))
            {
                sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {action} | {detail}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка записи лога: {ex.Message}");
        }
    }

    public string[] ReadLog() =>
        File.ReadAllLines(logFile);

    public string[] Search(string keyword) =>
        ReadLog().Where(line => line.Contains(keyword)).ToArray();

    public string[] SearchByDate(DateTime date) =>
        ReadLog().Where(line => line.StartsWith(date.ToString("yyyy-MM-dd"))).ToArray();

    public string[] SearchByTime(DateTime start, DateTime end) =>
        ReadLog().Where(line =>
        {
            DateTime dt = DateTime.Parse(line.Split('|')[0]);
            return dt >= start && dt <= end;
        }).ToArray();

    public void KeepOnlyCurrentHour()
    {
        var nowHour = DateTime.Now.Hour;
        var filtered = ReadLog().Where(line =>
        {
            DateTime dt = DateTime.Parse(line.Split('|')[0]);
            return dt.Hour == nowHour;
        });

        File.WriteAllLines(logFile, filtered);
    }
}

//////////////////////////////
//      КЛАСС BNRDiskInfo
//////////////////////////////
public class BNRDiskInfo
{
    private readonly BNRLog logger = new BNRLog();

    public void ShowDiskInfo()
    {
        try
        {
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (!drive.IsReady) continue;

                Console.WriteLine($"Диск: {drive.Name}");
                Console.WriteLine($"Размер: {drive.TotalSize}");
                Console.WriteLine($"Свободно: {drive.TotalFreeSpace}");
                Console.WriteLine($"Метка тома: {drive.VolumeLabel}");
                Console.WriteLine($"Файловая система: {drive.DriveFormat}");
                Console.WriteLine();

                logger.WriteLog("DiskInfo", $"Информация о диске {drive.Name}");
            }
        }
        catch (Exception ex)
        {
            logger.WriteLog("Error", ex.Message);
        }
    }
}

//////////////////////////////
//      КЛАСС BNRFileInfo
//////////////////////////////
public class BNRFileInfo
{
    private readonly BNRLog logger = new BNRLog();

    public void ShowFileInfo(string path)
    {
        try
        {
            FileInfo fi = new FileInfo(path);

            Console.WriteLine($"Полный путь: {fi.FullName}");
            Console.WriteLine($"Имя: {fi.Name}");
            Console.WriteLine($"Расширение: {fi.Extension}");
            Console.WriteLine($"Размер: {fi.Length} bytes");
            Console.WriteLine($"Создан: {fi.CreationTime}");
            Console.WriteLine($"Изменен: {fi.LastWriteTime}");

            logger.WriteLog("FileInfo", path);
        }
        catch (Exception ex)
        {
            logger.WriteLog("Error", ex.Message);
        }
    }
}

//////////////////////////////
//      КЛАСС BNRDirInfo
//////////////////////////////
public class BNRDirInfo
{
    private readonly BNRLog logger = new BNRLog();

    public void ShowDirInfo(string path)
    {
        try
        {
            DirectoryInfo di = new DirectoryInfo(path);

            Console.WriteLine($"Каталог: {di.FullName}");
            Console.WriteLine($"Дата создания: {di.CreationTime}");
            Console.WriteLine($"Кол-во файлов: {di.GetFiles().Length}");
            Console.WriteLine($"Кол-во поддиректорий: {di.GetDirectories().Length}");

            Console.WriteLine("Родительские директории:");
            DirectoryInfo parent = di.Parent;
            while (parent != null)
            {
                Console.WriteLine(parent.FullName);
                parent = parent.Parent;
            }

            logger.WriteLog("DirInfo", path);
        }
        catch (Exception ex)
        {
            logger.WriteLog("Error", ex.Message);
        }
    }
}

//////////////////////////////
//    КЛАСС BNRFileManager
//////////////////////////////
public class BNRFileManager
{
    BNRLog logger = new BNRLog();

    public void InspectDisk(string disk)
    {
        try
        {
            string dir = "BNRInspect";
            Directory.CreateDirectory(dir);

            string fileInfoPath = Path.Combine(dir, "bnrdirinfo.txt");

            using (StreamWriter sw = new StreamWriter(fileInfoPath))
            {
                foreach (var item in Directory.GetFileSystemEntries(disk))
                    sw.WriteLine(item);
            }

            string copy = Path.Combine(dir, "copy_bnrdirinfo.txt");
            File.Copy(fileInfoPath, copy);
            File.Delete(fileInfoPath);

            logger.WriteLog("InspectDisk", disk);
        }
        catch (Exception ex)
        {
            logger.WriteLog("Error", ex.Message);
        }
    }

    public void CopyFilesByExtension(string sourceDir, string ext)
    {
        try
        {
            string filesDir = "BNRFiles";
            Directory.CreateDirectory(filesDir);

            foreach (var file in Directory.GetFiles(sourceDir, $"*{ext}"))
            {
                string dest = Path.Combine(filesDir, Path.GetFileName(file));
                File.Copy(file, dest, true);
            }

            Directory.Move(filesDir, Path.Combine("BNRInspect", filesDir));

            logger.WriteLog("CopyByExt", $"{sourceDir}, {ext}");
        }
        catch (Exception ex)
        {
            logger.WriteLog("Error", ex.Message);
        }
    }

    public void ArchiveFiles()
    {
        try
        {
            string src = Path.Combine("BNRInspect", "BNRFiles");
            string zip = "bnrfiles.zip";

            if (Directory.Exists(src))
            {
                ZipFile.CreateFromDirectory(src, zip);
                ZipFile.ExtractToDirectory(zip, "BNRExtracted");
            }

            logger.WriteLog("Archive", src);
        }
        catch (Exception ex)
        {
            logger.WriteLog("Error", ex.Message);
        }
    }
}

//////////////////////////////
//         MAIN
//////////////////////////////
public class Program
{
    public static void Main()
    {
        BNRLog log = new BNRLog();
        BNRDiskInfo disk = new BNRDiskInfo();
        BNRFileInfo fileInfo = new BNRFileInfo();
        BNRDirInfo dirInfo = new BNRDirInfo();
        BNRFileManager manager = new BNRFileManager();

        Console.WriteLine("=== BNR Project Demo (Автоматический режим) ===\n");

        // *** ЗАДАННЫЕ ПУТИ ***
        string fixedFilePath = @"D:\Labs\2Kurs\ООП\1_ОсновыNET_Массивы_кортежи_строки.docx";
        string fixedDirectory = @"D:\Labs\2Kurs\ООП";
        string fixedDisk = @"D:\";
        string fixedSourceDir = @"D:\Labs\2Kurs";
        string fixedExtension = ".docx";

        ///// 1. Информация о дисках
        Console.WriteLine("Информация о дисках:\n");
        disk.ShowDiskInfo();

        ///// 2. Информация о файле
        Console.WriteLine("\nИнформация о файле:");
        if (File.Exists(fixedFilePath))
            fileInfo.ShowFileInfo(fixedFilePath);
        else
            Console.WriteLine("Файл не найден!");

        ///// 3. Информация о директории
        Console.WriteLine("\nИнформация о директории:");
        if (Directory.Exists(fixedDirectory))
            dirInfo.ShowDirInfo(fixedDirectory);
        else
            Console.WriteLine("Каталог не найден!");

        ///// 4. FileManager A
        manager.InspectDisk(fixedDisk);

        ///// 5. FileManager B
        manager.CopyFilesByExtension(fixedSourceDir, fixedExtension);

        ///// 6. FileManager C
        manager.ArchiveFiles();

        ///// 7. Поиск по логам
        Console.WriteLine("\nПоиск по логам (DiskInfo):");
        var results = log.Search("DiskInfo");
        foreach (var r in results) Console.WriteLine(r);

        log.KeepOnlyCurrentHour();

        Console.WriteLine("\n=== Готово ===");
    }
}
