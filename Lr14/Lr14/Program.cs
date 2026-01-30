using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Collections.Generic;

namespace LabThreadsAppDomains
{
    class Program
    {
        // === Для задач 3 и 4 ===
        static Thread primeThread;
        static bool primeThreadPaused = false;
        static bool primeThreadRunning = false;

        static AutoResetEvent evenDone = new AutoResetEvent(false);
        static AutoResetEvent evenTurn = new AutoResetEvent(true);
        static AutoResetEvent oddTurn = new AutoResetEvent(false);

        static Timer timer; // для задания 5

        static void Main(string[] args)
        {
            Console.WriteLine("=== ЗАДАНИЕ 1: ПРОЦЕССЫ ===");
            Task1_ShowProcesses();

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();

            Console.WriteLine("\n=== ЗАДАНИЕ 2: ДОМЕНЫ ===");
            Task2_AppDomains();

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();

            Console.WriteLine("\n=== ЗАДАНИЕ 3: ПОТОК С ПРОСТЫМИ ЧИСЛАМИ ===");
            Task3_PrimeThread();

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();

            Console.WriteLine("\n=== ЗАДАНИЕ 4: ДВА ПОТОКА ЧЕТ/НЕЧЕТ ===");
            Task4_TwoThreads();

            Console.WriteLine("\nНажмите Enter для продолжения...");
            Console.ReadLine();

            Console.WriteLine("\n=== ЗАДАНИЕ 5: TIMER ===");
            Task5_TimerTask();

            Console.WriteLine("\nНажмите Enter для выхода...");
            Console.ReadLine();
        }

        // ============================================================
        // 1. Все процессы
        // ============================================================
        static void Task1_ShowProcesses()
        {
            try
            {
                int count = 0;
                foreach (var p in Process.GetProcesses())
                {
                    try
                    {
                        if (count < 10) // Покажем только первые 10 процессов для наглядности
                        {
                            Console.WriteLine(
                                $"ID: {p.Id}\n" +
                                $"Имя: {p.ProcessName}\n" +
                                $"Приоритет: {p.BasePriority}\n" +
                                $"Запуск: {(p.StartTime.ToString() ?? "N/A")}\n" +
                                $"Состояние: {(p.Responding ? "Responding" : "Not responding")}\n" +
                                $"CPU: {p.TotalProcessorTime}\n" +
                                new string('-', 40)
                            );
                            count++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка при получении информации о процессе {p.ProcessName}: {ex.Message}");
                    }
                }
                Console.WriteLine($"Показано {count} процессов из {Process.GetProcesses().Length}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в Task1: {ex.Message}");
            }
        }

        // ============================================================
        // 2. Домен приложения - упрощенная версия для .NET Core
        // ============================================================
        static void Task2_AppDomains()
        {
            try
            {
                AppDomain domain = AppDomain.CurrentDomain;

                Console.WriteLine("Текущий домен: " + domain.FriendlyName);
                Console.WriteLine("Детали конфигурации:");

                // В .NET Core некоторые свойства могут быть недоступны
                Console.WriteLine($"  Base Directory: {AppContext.BaseDirectory}");

                Console.WriteLine("\nЗагруженные сборки:");
                foreach (var asm in domain.GetAssemblies())
                {
                    try
                    {
                        var name = asm.GetName();
                        Console.WriteLine($" * {name.Name} v{name.Version}");
                    }
                    catch
                    {
                        Console.WriteLine($" * {asm.FullName?.Substring(0, Math.Min(50, asm.FullName.Length))}...");
                    }
                }

                // Демонстрация работы с текущим доменом
                Console.WriteLine("\nДополнительная информация о текущем домене:");
                Console.WriteLine($"  IsDefaultAppDomain: {domain.IsDefaultAppDomain()}");
                Console.WriteLine($"  IsFullyTrusted: {domain.IsFullyTrusted}");

                // Пример загрузки сборки в текущий домен (она уже загружена)
                Console.WriteLine("\nПопытка загрузки сборки System.Xml.Linq в текущий домен:");
                try
                {
                    // Эта сборка уже должна быть загружена, если используется
                    var xmlAssembly = Assembly.Load("System.Xml.Linq, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b77a5c561934e089");
                    Console.WriteLine($"Сборка загружена: {xmlAssembly.GetName().Name}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке сборки: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в Task2: {ex.Message}");
            }
        }

        // ============================================================
        // 3. Поток простых чисел с управлением
        // ============================================================
        static void Task3_PrimeThread()
        {
            try
            {
                Console.Write("Введите n для простых чисел: ");
                int n = int.Parse(Console.ReadLine());

                primeThreadRunning = true;
                primeThread = new Thread(() => PrintPrimes(n))
                {
                    Name = "PrimeThread",
                    Priority = ThreadPriority.Normal,
                    IsBackground = true
                };

                Console.WriteLine("Запуск потока...");
                primeThread.Start();

                // Даем потоку поработать 2 секунды
                Thread.Sleep(2000);

                Console.WriteLine("\nПриостанавливаем поток...");
                primeThreadPaused = true;

                Thread.Sleep(2000);

                Console.WriteLine("Вывод информации о потоке:");
                Console.WriteLine($"  Имя: {primeThread.Name}");
                Console.WriteLine($"  ID: {primeThread.ManagedThreadId}");
                Console.WriteLine($"  Приоритет: {primeThread.Priority}");
                Console.WriteLine($"  Статус: {primeThread.ThreadState}");
                Console.WriteLine($"  IsAlive: {primeThread.IsAlive}");
                Console.WriteLine($"  IsBackground: {primeThread.IsBackground}");

                Console.WriteLine("\nВозобновляем поток...");
                primeThreadPaused = false;

                // Ждем завершения потока
                Console.WriteLine("Ожидание завершения потока...");
                primeThread.Join();

                Console.WriteLine("Поток завершен");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в Task3: {ex.Message}");
            }
        }

        static void PrintPrimes(int n)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter("primes.txt"))
                {
                    sw.WriteLine($"Простые числа от 1 до {n}:");
                    Console.WriteLine($"Простые числа от 1 до {n}:");

                    for (int i = 1; i <= n && primeThreadRunning; i++)
                    {
                        // Проверяем, не приостановлен ли поток
                        while (primeThreadPaused && primeThreadRunning)
                        {
                            Thread.Sleep(100);
                        }

                        if (IsPrime(i))
                        {
                            string message = $"Простое число: {i}";
                            Console.WriteLine(message);
                            sw.WriteLine(i);
                        }
                        Thread.Sleep(100); // Задержка для наглядности
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в PrintPrimes: {ex.Message}");
            }
            finally
            {
                primeThreadRunning = false;
            }
        }

        static bool IsPrime(int x)
        {
            if (x < 2) return false;
            for (int i = 2; i * i <= x; i++)
                if (x % i == 0) return false;
            return true;
        }

        // ============================================================
        // 4. Два потока: чётные и нечётные
        // ============================================================
        static void Task4_TwoThreads()
        {
            try
            {
                int n = 20;

                // Очистка файла перед записью
                File.WriteAllText("even_odd.txt", "");

                // --- (a) Разные скорости + изменение приоритета ---
                Console.WriteLine("\n(a) Чётные/нечётные с разной скоростью (без синхронизации):");

                Thread even = new Thread(() => PrintEven_Simple(n))
                {
                    Name = "EvenThread",
                    Priority = ThreadPriority.Normal,
                    IsBackground = true
                };

                Thread odd = new Thread(() => PrintOdd_Simple(n))
                {
                    Name = "OddThread",
                    Priority = ThreadPriority.Normal,
                    IsBackground = true
                };

                // Меняем приоритет (пункт 4a)
                odd.Priority = ThreadPriority.AboveNormal;

                even.Start();
                odd.Start();

                even.Join();
                odd.Join();

                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();

                // --- (b)(i) Сначала все чётные, потом нечётные ---
                Console.WriteLine("\n(b)(i) Сначала все чётные, потом нечётные:");
                File.AppendAllText("even_odd.txt", "\n=== Сначала четные, потом нечетные ===\n");

                Thread evenFirst = new Thread(() =>
                {
                    PrintEven_Simple(n);
                    Console.WriteLine("Even thread завершен, сигнализируем odd thread...");
                    evenDone.Set(); // сигнал нечётным
                })
                { IsBackground = true };

                Thread oddAfter = new Thread(() =>
                {
                    Console.WriteLine("Odd thread ждет сигнала...");
                    evenDone.WaitOne(); // ждать чётных
                    PrintOdd_Simple(n);
                })
                { IsBackground = true };

                evenFirst.Start();
                oddAfter.Start();

                evenFirst.Join();
                oddAfter.Join();

                Console.WriteLine("\nНажмите Enter для продолжения...");
                Console.ReadLine();

                // --- (b)(ii) Чередование ---
                Console.WriteLine("\n(b)(ii) Чередование: чётное, затем нечётное:");
                File.AppendAllText("even_odd.txt", "\n=== Чередование ===\n");

                // Сброс событий для чередования
                evenTurn.Set();
                oddTurn.Reset();

                Thread evenAlt = new Thread(() =>
                {
                    for (int i = 0; i <= n; i += 2)
                    {
                        evenTurn.WaitOne();
                        Console.WriteLine($"Even: {i}");
                        File.AppendAllText("even_odd.txt", $"Even: {i}\n");
                        Thread.Sleep(100);
                        oddTurn.Set();
                    }
                })
                { Name = "EvenAlternate", IsBackground = true };

                Thread oddAlt = new Thread(() =>
                {
                    for (int i = 1; i <= n; i += 2)
                    {
                        oddTurn.WaitOne();
                        Console.WriteLine($"Odd: {i}");
                        File.AppendAllText("even_odd.txt", $"Odd: {i}\n");
                        Thread.Sleep(100);
                        evenTurn.Set();
                    }
                })
                { Name = "OddAlternate", IsBackground = true };

                evenAlt.Start();
                oddAlt.Start();

                evenAlt.Join();
                oddAlt.Join();

                Console.WriteLine("\nВсе задачи Task4 завершены. Результаты в файле even_odd.txt");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в Task4: {ex.Message}");
            }
        }

        // Простая печать чётных
        static void PrintEven_Simple(int n)
        {
            try
            {
                for (int i = 0; i <= n; i += 2)
                {
                    Console.WriteLine($"Even: {i}");
                    File.AppendAllText("even_odd.txt", $"Even: {i}\n");
                    Thread.Sleep(150); // Чуть медленнее
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в PrintEven_Simple: {ex.Message}");
            }
        }

        // Простая печать нечётных
        static void PrintOdd_Simple(int n)
        {
            try
            {
                for (int i = 1; i <= n; i += 2)
                {
                    Console.WriteLine($"Odd: {i}");
                    File.AppendAllText("even_odd.txt", $"Odd: {i}\n");
                    Thread.Sleep(50); // Чуть быстрее
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в PrintOdd_Simple: {ex.Message}");
            }
        }

        // ============================================================
        // 5. Timer
        // ============================================================
        static void Task5_TimerTask()
        {
            try
            {
                Console.WriteLine("Запуск повторяющейся задачи с Timer...");
                Console.WriteLine("Таймер будет тикать каждые 2 секунды в течение 10 секунд");

                int tickCount = 0;
                int maxTicks = 5;

                timer = new Timer(
                    callback: (state) =>
                    {
                        tickCount++;
                        Console.WriteLine($"Timer tick #{tickCount}: {DateTime.Now:HH:mm:ss.fff}");
                        File.AppendAllText("timer_log.txt", $"{DateTime.Now:HH:mm:ss.fff} - Tick #{tickCount}\n");

                        if (tickCount >= maxTicks)
                        {
                            Console.WriteLine("Достигнут лимит тиков. Остановка таймера...");
                            timer?.Change(Timeout.Infinite, Timeout.Infinite);
                            timer?.Dispose();
                            Console.WriteLine("Таймер остановлен");
                        }
                    },
                    state: null,
                    dueTime: 1000,    // первый запуск через 1 секунду
                    period: 2000);    // повтор каждые 2 секунды

                Console.WriteLine("Таймер запущен. Нажмите Enter для принудительной остановки...");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в Task5: {ex.Message}");
            }
        }
    }
}