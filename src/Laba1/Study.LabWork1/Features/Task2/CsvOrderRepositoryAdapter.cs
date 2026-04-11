using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Study.LabWork1.Features.Task2;

public sealed class CsvOrderRepositoryAdapter : IOrderRepository
{
    private readonly string _filePath;

    public CsvOrderRepositoryAdapter(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Путь к csv-файлу не может быть пустым.", nameof(filePath));
        }

        _filePath = filePath;

        if (!File.Exists(_filePath))
        {
            File.WriteAllText(_filePath, "Id;CustomerName;ProductName;TotalAmount" + Environment.NewLine);
        }
    }

    public void Save(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var orders = ReadAllInternal();
        var existing = orders.FirstOrDefault(x => x.Id == order.Id);

        if (existing is not null)
        {
            orders.Remove(existing);
        }

        orders.Add(order);
        WriteAllInternal(orders);
    }

    public Order? GetById(int id)
    {
        return ReadAllInternal().FirstOrDefault(x => x.Id == id);
    }

    public IReadOnlyCollection<Order> GetAll()
    {
        return ReadAllInternal().AsReadOnly();
    }

    private List<Order> ReadAllInternal()
    {
        var result = new List<Order>();

        if (!File.Exists(_filePath))
        {
            return result;
        }

        var lines = File.ReadAllLines(_filePath);

        foreach (var line in lines.Skip(1))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            var parts = line.Split(';');
            if (parts.Length != 4)
            {
                continue;
            }

            int id = int.Parse(parts[0], CultureInfo.InvariantCulture);
            string customerName = parts[1];
            string productName = parts[2];
            decimal totalAmount = decimal.Parse(parts[3], CultureInfo.InvariantCulture);

            result.Add(new Order(id, customerName, productName, totalAmount));
        }

        return result;
    }

    private void WriteAllInternal(IEnumerable<Order> orders)
    {
        using var writer = new StreamWriter(_filePath, false);
        writer.WriteLine("Id;CustomerName;ProductName;TotalAmount");

        foreach (var order in orders.OrderBy(x => x.Id))
        {
            writer.WriteLine(string.Join(";",
                order.Id.ToString(CultureInfo.InvariantCulture),
                order.CustomerName,
                order.ProductName,
                order.TotalAmount.ToString(CultureInfo.InvariantCulture)));
        }
    }
}
