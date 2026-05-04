using System.Diagnostics;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask1.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask1;

public sealed class SemaphoreService : IPrimeCounter
{
    private Semaphore? _semaphore;
    private int _primeCount;
    private readonly List<int> _foundPrimes = new List<int>();

    public PrimeCountResultDto CountPrimes(int start, int end, int threadCount)
    {
        ValidateInput(start, end, threadCount);

        _primeCount = 0;
        _foundPrimes.Clear();
        _semaphore = new Semaphore(1, 1);

        var stopwatch = Stopwatch.StartNew();
        Thread[] threads = CreateThreads(start, end, threadCount);

        foreach (Thread thread in threads)
        {
            thread.Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        stopwatch.Stop();

        return new PrimeCountResultDto
        {
            PrimeCount = _primeCount,
            ExecutionTime = stopwatch.Elapsed,
            ThreadCount = threadCount,
            SynchronizationType = GetVersionName(),
            FoundPrimes = _foundPrimes.OrderBy(number => number).ToList()
        };
    }

    public string GetVersionName()
    {
        return "Semaphore";
    }

    private Thread[] CreateThreads(int start, int end, int threadCount)
    {
        Thread[] threads = new Thread[threadCount];
        int totalNumbers = end - start + 1;
        int partSize = totalNumbers / threadCount;
        int remainder = totalNumbers % threadCount;

        int currentStart = start;

        for (int i = 0; i < threadCount; i++)
        {
            int localThreadNumber = i + 1;
            int localStart = currentStart;
            int currentPartSize = partSize + (i < remainder ? 1 : 0);
            int localEnd = localStart + currentPartSize - 1;

            threads[i] = new Thread(() => ProcessRange(localStart, localEnd, localThreadNumber));

            currentStart = localEnd + 1;
        }

        return threads;
    }

    private void ProcessRange(int start, int end, int threadNumber)
    {
        for (int number = start; number <= end; number++)
        {
            Console.WriteLine($"Thread {threadNumber}: checks {number}");

            if (IsPrime(number))
            {
                _semaphore!.WaitOne();

                try
                {
                    _primeCount++;
                    _foundPrimes.Add(number);
                    Console.WriteLine($"Thread {threadNumber}: found prime number {number}");
                }
                finally
                {
                    _semaphore.Release();
                }
            }
        }
    }

    private static bool IsPrime(int number)
    {
        if (number < 2)
        {
            return false;
        }

        if (number == 2)
        {
            return true;
        }

        if (number % 2 == 0)
        {
            return false;
        }

        int border = (int)Math.Sqrt(number);

        for (int divisor = 3; divisor <= border; divisor += 2)
        {
            if (number % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }

    private static void ValidateInput(int start, int end, int threadCount)
    {
        if (start > end)
        {
            throw new ArgumentException("Index error.");
        }

        if (threadCount <= 0)
        {
            throw new ArgumentException("Neagtive amount of threads.");
        }
    }
}
