using System;
using System.IO;
using System.Threading;

public class FileLogger
{
    private readonly string _filePath;
    private readonly object _lock = new object();
    private int _lineCounter = 0;

    public FileLogger(string filePath)
    {
        _filePath = filePath;
    }

    public void Initialize()
    {
        try
        {
            Directory.CreateDirectory("/log");

            if (File.Exists(_filePath))
            {
                File.Delete(_filePath);
            }

            string firstLine =
                $"0, 0, {GetTimestamp()}{Environment.NewLine}";

            File.WriteAllText(_filePath, firstLine);

            _lineCounter = 0;

            Console.WriteLine("Log file initialized.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Failed to initialize log file:");
            Console.WriteLine(ex.Message);
            Environment.Exit(1);
        }
    }

    public void WriteLine(int threadId)
    {
        lock (_lock)
        {
            _lineCounter++;

            string line =
                $"{_lineCounter}, {threadId}, {GetTimestamp()}{Environment.NewLine}";

            try
            {
                using (var stream = new FileStream(
                    _filePath,
                    FileMode.Append,
                    FileAccess.Write,
                    FileShare.None))
                using (var writer = new StreamWriter(stream))
                {
                    writer.Write(line);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("File write error:");
                Console.WriteLine(ex.Message);
            }
        }
    }

    private string GetTimestamp()
    {
        return DateTime.Now.ToString("HH:mm:ss.fff");
    }
}