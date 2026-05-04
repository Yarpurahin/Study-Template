using System.Diagnostics;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask2;
using Study.LabWork2.Abstractions.Feature.Task1.SubTask2.DtoModels;

namespace Study.LabWork2.Feature.Task1.SubTask2;

public sealed class NumberSetProcessor : INumberSetProcessor
{
    private const int SetsCount = 15;
    private const int NumbersInSet = 100;
    private const int MinValue = 1;
    private const int MaxValue = 100;
    private const int RandomSeed = 24;

    private readonly int _maxConcurrentThreads;
    private readonly string _setsFilePath;

    private readonly object _resultsLocker = new object();
    private readonly Mutex _totalSumMutex = new Mutex();

    private readonly List<ResultEntryDto> _results = new List<ResultEntryDto>();
    private int _totalSum;
    private TimeSpan _executionTime;

    public NumberSetProcessor(int maxConcurrentThreads = 3, string? setsFilePath = null)
    {
        if (maxConcurrentThreads <= 0)
        {
            throw new ArgumentException("Negarive amount of threads.");
        }

        _maxConcurrentThreads = maxConcurrentThreads;
        _setsFilePath = setsFilePath ?? Path.Combine(AppContext.BaseDirectory, "number_sets.txt");
    }

    public void Process()
    {
        _results.Clear();
        _totalSum = 0;
        _executionTime = TimeSpan.Zero;

        EnsureNumberSetsFileExists();

        int[][] numberSets = LoadNumberSets();
        var semaphore = new Semaphore(_maxConcurrentThreads, _maxConcurrentThreads);
        Thread[] threads = new Thread[numberSets.Length];

        var stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < numberSets.Length; i++)
        {
            int setNumber = i + 1;
            int[] numbers = numberSets[i];

            threads[i] = new Thread(() => ProcessSet(setNumber, numbers, semaphore));
        }

        foreach (Thread thread in threads)
        {
            thread.Start();
        }

        foreach (Thread thread in threads)
        {
            thread.Join();
        }

        stopwatch.Stop();
        _executionTime = stopwatch.Elapsed;
    }

    public ProcessingResultDto GetResult()
    {
        return new ProcessingResultDto
        {
            Results = _results.OrderBy(result => result.SetNumber).ToList(),
            TotalSum = _totalSum,
            ExecutionTime = _executionTime,
            ProcessedSetsCount = _results.Count
        };
    }

    private void ProcessSet(int setNumber, int[] numbers, Semaphore semaphore)
    {
        semaphore.WaitOne();

        try
        {
            int sum = numbers.Sum();
            int threadId = Thread.CurrentThread.ManagedThreadId;

            Console.WriteLine($"Thread {threadId}: set {setNumber}, sum = {sum}");

            lock (_resultsLocker)
            {
                _results.Add(new ResultEntryDto
                {
                    SetNumber = setNumber,
                    Sum = sum,
                    ThreadId = threadId
                });
            }

            _totalSumMutex.WaitOne();

            try
            {
                _totalSum += sum;
            }
            finally
            {
                _totalSumMutex.ReleaseMutex();
            }
        }
        finally
        {
            semaphore.Release();
        }
    }

    private void EnsureNumberSetsFileExists()
    {
        if (File.Exists(_setsFilePath))
        {
            return;
        }

        Random random = new Random(RandomSeed);
        List<string> lines = new List<string>();

        for (int i = 0; i < SetsCount; i++)
        {
            int[] numbers = new int[NumbersInSet];

            for (int j = 0; j < NumbersInSet; j++)
            {
                numbers[j] = random.Next(MinValue, MaxValue + 1);
            }

            lines.Add(string.Join(' ', numbers));
        }

        File.WriteAllLines(_setsFilePath, lines);
    }

    private int[][] LoadNumberSets()
    {
        string[] lines = File.ReadAllLines(_setsFilePath);

        if (lines.Length != SetsCount)
        {
            throw new InvalidOperationException($"File must contain exactly {SetsCount} sets of numbers.");
        }

        int[][] result = new int[SetsCount][];

        for (int i = 0; i < lines.Length; i++)
        {
            int[] numbers = lines[i]
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Select(int.Parse)
                .ToArray();

            if (numbers.Length != NumbersInSet)
            {
                throw new InvalidOperationException($"Set {i + 1} must contain exactly {NumbersInSet} numbers.");
            }

            result[i] = numbers;
        }

        return result;
    }
}
