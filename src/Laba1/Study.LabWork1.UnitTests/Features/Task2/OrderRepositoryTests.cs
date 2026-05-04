using System;
using System.IO;
using NUnit.Framework;
using Study.LabWork1.Features.Task2;

namespace Study.LabWork1.UnitTests.Features.Task2;

public class OrderRepositoryTests
{
    [Test]
    public void InMemoryRepository_ShouldSaveAndReturnOrder()
    {
        IOrderRepository repository = new InMemoryOrderRepositoryAdapter();
        var order = new Order(1, "Ivan", "Laptop", 1200m);

        repository.Save(order);
        var actual = repository.GetById(1);

        Assert.That(actual, Is.Not.Null);
        Assert.That(actual!.Id, Is.EqualTo(1));
        Assert.That(actual.CustomerName, Is.EqualTo("Ivan"));
        Assert.That(actual.ProductName, Is.EqualTo("Laptop"));
        Assert.That(actual.TotalAmount, Is.EqualTo(1200m));
    }

    [Test]
    public void InMemoryRepository_ShouldReturnAllOrders()
    {
        IOrderRepository repository = new InMemoryOrderRepositoryAdapter();

        repository.Save(new Order(1, "Ivan", "Laptop", 1200m));
        repository.Save(new Order(2, "Petr", "Mouse", 50m));

        var orders = repository.GetAll();

        Assert.That(orders.Count, Is.EqualTo(2));
    }

    [Test]
    public void CsvRepository_ShouldSaveAndReturnOrder()
    {
        string filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.csv");

        try
        {
            IOrderRepository repository = new CsvOrderRepositoryAdapter(filePath);
            var order = new Order(10, "Anna", "Phone", 999.99m);

            repository.Save(order);
            var actual = repository.GetById(10);

            Assert.That(actual, Is.Not.Null);
            Assert.That(actual!.Id, Is.EqualTo(10));
            Assert.That(actual.CustomerName, Is.EqualTo("Anna"));
            Assert.That(actual.ProductName, Is.EqualTo("Phone"));
            Assert.That(actual.TotalAmount, Is.EqualTo(999.99m));
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }

    [Test]
    public void CsvRepository_ShouldReplaceOrderWithSameId()
    {
        string filePath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}.csv");

        try
        {
            IOrderRepository repository = new CsvOrderRepositoryAdapter(filePath);

            repository.Save(new Order(1, "Ivan", "Laptop", 1000m));
            repository.Save(new Order(1, "Ivan", "Laptop Pro", 1500m));

            var actual = repository.GetById(1);
            var orders = repository.GetAll();

            Assert.That(orders.Count, Is.EqualTo(1));
            Assert.That(actual, Is.Not.Null);
            Assert.That(actual!.ProductName, Is.EqualTo("Laptop Pro"));
            Assert.That(actual.TotalAmount, Is.EqualTo(1500m));
        }
        finally
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}
