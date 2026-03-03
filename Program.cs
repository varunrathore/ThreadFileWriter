using System;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;

class Program
{
    private const string FilePath = "/log/out.txt";

    static async Task Main(string[] args)
    {
        Console.WriteLine("Starting Thread File Writer...");

        SetupGlobalExceptionHandling();

        var logger = new FileLogger(FilePath);

        logger.Initialize();

        List<Task> tasks = new List<Task>();

        for (int i = 0; i < 10; i++)
        {
            tasks.Add(Task.Run(() => Worker(logger)));
        }

        await Task.WhenAll(tasks);

        Console.WriteLine("All threads completed successfully.");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }

    static void Worker(FileLogger logger)
    {
        try
        {
            int threadId = Thread.CurrentThread.ManagedThreadId;

            for (int i = 0; i < 10; i++)
            {
                logger.WriteLine(threadId);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Worker thread error:");
            Console.WriteLine(ex.Message);
        }
    }

    static void SetupGlobalExceptionHandling()
    {
        AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
        {
            Console.WriteLine("Unhandled exception occurred:");
            Console.WriteLine(e.ExceptionObject.ToString());
        };
    }
}