//namespace Study.LabWork2;

//public static class Program
//{
//    public static void Main()
//    {
//        // todo: какая-то обертка для вызова классов заданий
//    }
//}


using System.Text.Json;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;
using Study.LabWork2.Feature.Task1.SubTask1;
using Study.LabWork2.Feature.Task1.SubTask2;
using Study.LabWork2.Feature.Task2;

Console.OutputEncoding = System.Text.Encoding.UTF8;


RunTask11();
RunTask12();
RunTask2();

Console.WriteLine();
Console.WriteLine("Task ended");
Console.ReadKey();

static void RunTask11()
{

    Console.WriteLine("=== Task 1.1 ===");
    Console.WriteLine("Prime numbers from 1 to 10 000");
    Console.WriteLine();

    int start = 1;
    int end = 100;
    int threadCount = 4;

    var monitorService = new MonitorService();
    var monitorResult = monitorService.CountPrimes(start, end, threadCount);

    Console.WriteLine();
    Console.WriteLine("Result Monitor:");
    Console.WriteLine($"Amount of prime numbers: {monitorResult.PrimeCount}");
    Console.WriteLine($"Amount of Threads: {monitorResult.ThreadCount}");
    Console.WriteLine($"Execution time: {monitorResult.ExecutionTime}");
    Console.WriteLine();

    var mutexService = new MutexService();
    var mutexResult = mutexService.CountPrimes(start, end, threadCount);

    Console.WriteLine();
    Console.WriteLine("Result Mutex:");
    Console.WriteLine($"Amount of prime numbers: {mutexResult.PrimeCount}");
    Console.WriteLine($"Amount of Threads: {mutexResult.ThreadCount}");
    Console.WriteLine($"Execution time: {mutexResult.ExecutionTime}");
    Console.WriteLine();

    var semaphoreService = new SemaphoreService();
    var semaphoreResult = semaphoreService.CountPrimes(start, end, threadCount);

    Console.WriteLine();
    Console.WriteLine("Result Semaphore:");
    Console.WriteLine($"Amount of prime numbers: {semaphoreResult.PrimeCount}");
    Console.WriteLine($"Amount of Threads: {semaphoreResult.ThreadCount}");
    Console.WriteLine($"Execution time: {semaphoreResult.ExecutionTime}");
    Console.WriteLine();
}

static void RunTask12()
{
    Console.WriteLine("=== Task 1.2 ===");
    Console.WriteLine("Processing of the 15 number sets");
    Console.WriteLine();

    var processor = new NumberSetProcessor(maxConcurrentThreads: 3);

    processor.Process();

    var result = processor.GetResult();

    Console.WriteLine();
    Console.WriteLine("Sums of the sets:");

    foreach (var item in result.Results)
    {
        Console.WriteLine(
            $"Set {item.SetNumber}: sum = {item.Sum}, thread = {item.ThreadId}");
    }

    Console.WriteLine();
    Console.WriteLine($"Total sum: {result.TotalSum}");
    Console.WriteLine($"Amount of sets: {result.ProcessedSetsCount}");
    Console.WriteLine($"Execution time: {result.ExecutionTime}");
    Console.WriteLine();
}

static void RunTask2()
{
    Console.WriteLine("Task 2");
    Console.WriteLine("=== Sync/async requests ===");
    Console.WriteLine();

    ServerConfigDto[] servers =
    {
        new ServerConfigDto
        {
            Name = "Post 1",
            Url = "https://jsonplaceholder.typicode.com/posts/1"
        },
        new ServerConfigDto
        {
            Name = "Post 2",
            Url = "https://jsonplaceholder.typicode.com/photos/1"
        },
        new ServerConfigDto
        {
            Name = "Post 3",
            Url = "https://jsonplaceholder.typicode.com/users/1"
        }
    };

    Console.WriteLine("Synchronous version:");
    Console.WriteLine();

    var synchronousApp = new SynchronousServerRequestApp();
    var syncResult = synchronousApp.ExecuteRequests<JsonElement>(servers);

    Console.WriteLine();
    Console.WriteLine("Summary:");
    Console.WriteLine($"Succesful: {syncResult.SuccessfulRequests}");
    Console.WriteLine($"Errors: {syncResult.FailedRequests}");
    Console.WriteLine($"Execution time: {syncResult.TotalExecutionTime}");
    Console.WriteLine();

    Console.WriteLine("Asynchronous version:");
    Console.WriteLine();

    var asynchronousApp = new AsynchronousServerRequestApp();
    var asyncResult = asynchronousApp.ExecuteRequests<JsonElement>(servers);

    Console.WriteLine();
    Console.WriteLine("Summary:");
    Console.WriteLine($"Succesful: {asyncResult.SuccessfulRequests}");
    Console.WriteLine($"Errors: {asyncResult.FailedRequests}");
    Console.WriteLine($"Execution time: {asyncResult.TotalExecutionTime}");
    Console.WriteLine();
}
