using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== TPL / Parallel / BlockingCollection demo ===\n");

        // 1) Длительная задача на основе Task: Решето Эратосфена
        int limit = 3_000_000;
        Console.WriteLine("1) Задача: поиск простых чисел (решето Эратосфена)");
        Console.WriteLine($"   limit = {limit:N0}");

        var sw = Stopwatch.StartNew();
        Task<int[]> primesTask = Task.Run(() => SieveParallel(limit));

        Console.WriteLine($"   Task ID: {primesTask.Id}, Status: {primesTask.Status}, IsCompleted: {primesTask.IsCompleted}");
        await Task.Delay(200);
        Console.WriteLine($"   После 200 ms: Task ID: {primesTask.Id}, Status: {primesTask.Status}, IsCompleted: {primesTask.IsCompleted}");

        int[] primes = await primesTask;
        sw.Stop();
        Console.WriteLine($"   Task завершена. Найдено простых чисел: {primes.Length}. Время: {sw.Elapsed.TotalSeconds:F3}s\n");

        // Последовательная реализация
        Console.WriteLine("   Последовательная реализация:");
        sw.Restart();
        int[] seq = SieveSequential(limit);
        sw.Stop();
        Console.WriteLine($"   Время последовательного метода: {sw.Elapsed.TotalSeconds:F3}s\n");

        // 2) CancellationToken
        Console.WriteLine("2) Задача с CancellationToken (отменим через 1 сек)");
        var cts = new CancellationTokenSource();
        var token = cts.Token;

        Task cancelTask = Task.Run(() =>
        {
            for (int i = 0; i < 10_000_000; i++)
            {
                token.ThrowIfCancellationRequested();
            }
        }, token);

        cts.CancelAfter(1000);
        try
        {
            await cancelTask;
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("   Задача была отменена корректно.\n");
        }

        // 3) Три задачи → четвертая
        Console.WriteLine("3) Три задачи с возвратом результата -> 4-я задача агрегирует результаты");
        Task<double> tA = Task.Run(() => ComputeA());
        Task<double> tB = Task.Run(() => ComputeB());
        Task<double> tC = Task.Run(() => ComputeC());

        double[] results = await Task.WhenAll(tA, tB, tC);
        double aggregated = results.Sum();
        Console.WriteLine($"   Результаты: A={results[0]:F4}, B={results[1]:F4}, C={results[2]:F4}");
        Console.WriteLine($"   Агрегированная сумма: {aggregated:F4}\n");

        // 4) Продолжения
        Console.WriteLine("4) Продолжения:");
        Task<int> task1 = Task.Run(() => 2);
        Task<int> task2 = Task.Run(() => 3);
        Task<int> task3 = Task.Run(() => 5);

        Task continuation = Task.WhenAll(task1, task2, task3)
                                .ContinueWith(prev =>
                                {
                                    var r1 = task1.Result;
                                    var r2 = task2.Result;
                                    var r3 = task3.Result;
                                    Console.WriteLine($"   ContinueWith: r1={r1}, r2={r2}, r3={r3}, product={r1 * r2 * r3}");
                                });
        await continuation;

        var awaiter = GetValueAsync().GetAwaiter();
        awaiter.OnCompleted(() =>
        {
            int r = awaiter.GetResult();
            Console.WriteLine($"   GetAwaiter/GetResult: {r}\n");
        });

        // 5) Parallel.For и ForEach
        Console.WriteLine("5) Parallel.For и Parallel.ForEach");
        int N = 2_000_000;
        int[] arr = Enumerable.Range(0, N).ToArray();

        sw.Restart();
        int[] out1 = new int[N];
        for (int i = 0; i < N; i++) out1[i] = arr[i] * 2;
        sw.Stop();
        Console.WriteLine($"   Обычный for: {sw.Elapsed.TotalSeconds:F3}s");

        sw.Restart();
        int[] out2 = new int[N];
        Parallel.For(0, N, i => out2[i] = arr[i] * 2);
        sw.Stop();
        Console.WriteLine($"   Parallel.For: {sw.Elapsed.TotalSeconds:F3}s");

        var list = arr.ToList();
        var bag = new ConcurrentBag<int>();
        sw.Restart();
        Parallel.ForEach(list, x => bag.Add(x * 2));
        sw.Stop();
        Console.WriteLine($"   Parallel.ForEach + ConcurrentBag: {sw.Elapsed.TotalSeconds:F3}s\n");

        // 6) Parallel.Invoke
        Console.WriteLine("6) Parallel.Invoke");
        sw.Restart();
        Parallel.Invoke(
            () => { Thread.Sleep(200); Console.WriteLine("   Invoke action 1"); },
            () => { Thread.Sleep(300); Console.WriteLine("   Invoke action 2"); },
            () => { Thread.Sleep(150); Console.WriteLine("   Invoke action 3"); }
        );
        sw.Stop();
        Console.WriteLine($"   Parallel.Invoke время: {sw.Elapsed.TotalSeconds:F3}s\n");

        // 7) BlockingCollection
        Console.WriteLine("7) BlockingCollection — поставщики и покупатели");
        await RunBlockingCollectionScenario();

        // 8) async / await
        Console.WriteLine("8) async / await");
        sw.Restart();
        string asyncRes = await ExampleAsyncMethod(1500);
        sw.Stop();
        Console.WriteLine($"   Async method returned: {asyncRes}, time={sw.Elapsed.TotalSeconds:F3}s");

        Console.WriteLine("\n=== Demo завершён ===");
    }

    // ====================== Методы ======================
    static int[] SieveSequential(int n)
    {
        if (n < 2) return Array.Empty<int>();
        bool[] isPrime = new bool[n + 1];
        for (int i = 2; i <= n; i++) isPrime[i] = true;
        int lim = (int)Math.Sqrt(n);
        for (int p = 2; p <= lim; p++)
            if (isPrime[p])
                for (int i = p * p; i <= n; i += p)
                    isPrime[i] = false;
        return Enumerable.Range(2, n - 1).Where(x => isPrime[x]).ToArray();
    }

    static int[] SieveParallel(int n)
    {
        if (n < 2) return Array.Empty<int>();
        bool[] isPrime = new bool[n + 1];
        for (int i = 2; i <= n; i++) isPrime[i] = true;
        int lim = (int)Math.Sqrt(n);
        for (int p = 2; p <= lim; p++)
        {
            if (!isPrime[p]) continue;
            int start = p * p;
            int step = p;
            Parallel.ForEach(Partitioner.Create(start, n + 1, step),
                range =>
                {
                    for (int i = range.Item1; i < range.Item2; i += step)
                        isPrime[i] = false;
                });
        }
        return Enumerable.Range(2, n - 1).Where(i => isPrime[i]).ToArray();
    }

    static double ComputeA() { double s = 0; for (int i = 1; i <= 1_000_000; i++) s += Math.Sqrt(i); return s % 1000; }
    static double ComputeB() { double s = 1; for (int i = 1; i <= 200_000; i++) s += Math.Log(i + 1); return s % 1000; }
    static double ComputeC() { double s = 0; for (int i = 1; i <= 500_000; i++) s += Math.Sin(i); return (s + 1000) % 1000; }

    static async Task<string> ExampleAsyncMethod(int delayMs)
    {
        await Task.Delay(delayMs);
        return $"Done after {delayMs}ms";
    }

    static async Task<int> GetValueAsync()
    {
        await Task.Delay(100);
        return 777;
    }

    static async Task RunBlockingCollectionScenario()
    {
        var warehouse = new BlockingCollection<string>();
        object printLock = new();

        string[][] supplierProducts = new string[5][]
        {
            new[] { "Холодильник A1", "Холодильник A2", "Холодильник A3" },
            new[] { "Стиралка B1", "Стиралка B2" },
            new[] { "Телевизор C1", "Телевизор C2", "Телевизор C3" },
            new[] { "Микроволновка D1", "Микроволновка D2" },
            new[] { "Пылесос E1", "Пылесос E2", "Пылесос E3" }
        };

        int[] supplierDelays = new[] { 400, 700, 300, 500, 600 };
        var producers = new List<Task>();
        for (int s = 0; s < supplierProducts.Length; s++)
        {
            int si = s;
            producers.Add(Task.Run(async () =>
            {
                foreach (var product in supplierProducts[si])
                {
                    await Task.Delay(supplierDelays[si]);
                    warehouse.Add(product);
                    lock (printLock)
                        Console.WriteLine($"   [Поставщик {si + 1}] доставил: {product}. Склад: [{string.Join(", ", warehouse.ToArray())}]");
                }
            }));
        }

        var consumers = new List<Task>();
        for (int c = 0; c < 10; c++)
        {
            int ci = c;
            consumers.Add(Task.Run(async () =>
            {
                await Task.Delay(100 * (ci % 3));
                if (warehouse.TryTake(out string item))
                {
                    lock (printLock)
                        Console.WriteLine($"   [Покупатель {ci + 1}] купил: {item}. Склад: [{string.Join(", ", warehouse.ToArray())}]");
                }
                else
                {
                    lock (printLock)
                        Console.WriteLine($"   [Покупатель {ci + 1}] пришёл и ушёл — товара нет.");
                }
            }));
        }

        await Task.WhenAll(producers);
        warehouse.CompleteAdding();
        await Task.WhenAll(consumers);

        Console.WriteLine("   BlockingCollection сценарий завершён.\n");
    }
}
