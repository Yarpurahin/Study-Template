using Study.LabWork1.Features.Task2;
using Study.LabWork1.Shared.Abstractions;

namespace Study.LabWork1.Shared.Services;

/// <summary>
/// Реализация заданий Л/Р
/// </summary>
public class RunService : IRunService
{
    /// <summary>
    /// Задание 1
    /// </summary>
    public void RunTask1()
    {
        Console.WriteLine("Task 1 done");
    }

    /// <summary>
    /// Задание 2
    /// </summary>
    public void RunTask2()
    {
        Console.WriteLine("Task 2: Adapter and Port");

        IOrderRepository memoryRepository = new InMemoryOrderRepositoryAdapter();
        memoryRepository.Save(new Order(1, "Ivan", "Laptop", 1500m));
        memoryRepository.Save(new Order(2, "Anna", "Phone", 999.99m));

        Console.WriteLine("In-memory repository:");
        foreach (var order in memoryRepository.GetAll())
        {
            Console.WriteLine(order);
        }

        IOrderRepository csvRepository = new CsvOrderRepositoryAdapter("orders.csv");
        csvRepository.Save(new Order(10, "Petr", "Keyboard", 120m));
        csvRepository.Save(new Order(11, "Maria", "Mouse", 45.5m));

        Console.WriteLine("CSV repository:");
        foreach (var order in csvRepository.GetAll())
        {
            Console.WriteLine(order);
        }
    }

    /// <summary>
    /// Задание 3
    /// </summary>
    public void RunTask3()
    {
        Console.WriteLine("Task 3 done");
    }
}
