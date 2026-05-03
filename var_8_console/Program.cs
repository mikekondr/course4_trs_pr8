using System.Diagnostics;

namespace var_8_console
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            await RunAsync();
            RunSync();
        }

        static async Task RunAsync()
        {
            Console.WriteLine("\n--- Асинхронне виконання задач ---");

            CancellationTokenSource cts = new CancellationTokenSource();

            Task<string> task1 = SimulateWorkAsync("Задача 1", cts.Token);
            Task<string> task2 = SimulateWorkAsync("Задача 2", cts.Token);
            Task<string> task3 = SimulateWorkAsync("Задача 3", cts.Token);
            Task<string>[] tasks = { task1, task2, task3 };

            Task<Task<string>> anyTask = Task.WhenAny(tasks);

            int i = 0;
            while (!anyTask.IsCompleted)
            {
                Console.WriteLine("Очікування завершення будь-якої задачі... {0} сек", (float)(i * 0.5));
                Thread.Sleep(500);
                i++;
            }
            cts.Cancel();
            string result = await await anyTask;

            Console.WriteLine($"\nПерша завершена задача: {result}. Решту завдань скасовано.\n");
        }

        static void RunSync()
        {
            Console.WriteLine("\n--- Синхронне виконання задач ---");

            CancellationTokenSource cts = new CancellationTokenSource();

            Task<string> task1 = SimulateWorkAsync("Задача 1", cts.Token);
            Task<string> task2 = SimulateWorkAsync("Задача 2", cts.Token);
            Task<string> task3 = SimulateWorkAsync("Задача 3", cts.Token);
            Task<string>[] tasks = { task1, task2, task3 };

            int anyTask = Task.WaitAny(tasks);

            int i = 0;
            while (!tasks[anyTask].IsCompleted)
            {
                Console.WriteLine("Очікування завершення будь-якої задачі... {0} сек", (float)(i * 0.5));
                Thread.Sleep(500);
                i++;
            }
            cts.Cancel();
            string result = tasks[anyTask].Result;

            Console.WriteLine($"\nПерша завершена задача: {result}. Решту завдань скасовано.\n");
        }

        static async Task<string> SimulateWorkAsync(string taskName, CancellationToken ct)
        {
            Random rnd = new Random();
            int delay = rnd.Next(2000, 6000);

            Console.WriteLine($"[{taskName} ({delay / 1000.0:0.00} сек)] розпочато...");
            await Task.Delay(delay, ct);
            Console.WriteLine($"[{taskName}] ЗАВЕРШЕНО.");
            
            return taskName;
        }
    }
}