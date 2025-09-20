using System;
using System.IO;
using System.Threading;

class FileCOPY
{
    static ManualResetEvent pause = new ManualResetEvent(true); // threadi dayandrib davam etdrmey ucn
    static bool exit = false;

    static void Main()
    {
        string desk = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        string[] files = Directory.GetFiles(desk);

        if (files.Length == 0)
        {
            Console.WriteLine("Desktop-da fayl yoxdur");
            return;
        }

        
        Console.WriteLine("Desktop-da olan fayllar:");
        foreach (var f in files)
        {
            Console.WriteLine(Path.GetFileName(f));
        }

        
        string srcName;
        string srcFile;
        while (true)
        {
            Console.Write("\nKocurmek istediyin fayln adin daxil et: ");
            srcName = Console.ReadLine();
            srcFile = Path.Combine(desk, srcName);
            if (File.Exists(srcFile)) break;
            Console.WriteLine("Bele fayl Desktop-da yoxdu yeniden yaz");
        }

        Console.WriteLine($"Secilen fayl: {srcName}");

       
        Console.Write("Yeni faylin adini yeni hara kocureceksiz onu daxil edin: ");
        string destName = Console.ReadLine();
        if (string.IsNullOrEmpty(destName))
            destName = srcName;
        string destFile = Path.Combine(desk, destName);

        Thread copyThread = new Thread(() => CopyFile(srcFile, destFile));
        copyThread.Start();

        Console.WriteLine("\nIdare Et: P = Pause, R = Resume, X = Exit\n");

        while (!exit)
        {
            var key = Console.ReadKey(true);
            if (key.Key == ConsoleKey.P)
            {
                pause.Reset();
                Console.WriteLine("\nKocurme dayandirildi - Resume ucun R bas");
            }
            else if (key.Key == ConsoleKey.R)
            {
                pause.Set();
                Console.WriteLine("\nKocurme davam edir..");
            }
            else if (key.Key == ConsoleKey.X)
            {
                exit = true;
                pause.Set();
            }
        }

        copyThread.Join();
        Console.WriteLine("\nKocurme bitti !");
    }

    static void CopyFile(string srcFile, string destFile)
    {
        try
        {
            using FileStream r = new FileStream(srcFile, FileMode.Open, FileAccess.Read);
            using FileStream w = new FileStream(destFile, FileMode.Create, FileAccess.Write);

            long totalSize = r.Length;
            long copied = 0;
            byte[] buffer = new byte[512];
            int lastPercent = 0;

            int bytesRead;
            while ((bytesRead = r.Read(buffer, 0, buffer.Length)) > 0)
            {
                pause.WaitOne();
                if (exit) break;

                w.Write(buffer, 0, bytesRead);
                copied += bytesRead;

                int percent = (int)((copied * 100) / totalSize);
                if (percent != lastPercent)
                {
                    Console.Write($"\rLoading... {percent}%");
                    lastPercent = percent;
                }

                Thread.Sleep(500);
            }

            Console.WriteLine($"\nFayl kocuruldu: {destFile}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nXeta: {ex.Message}");
        }
    }
}
