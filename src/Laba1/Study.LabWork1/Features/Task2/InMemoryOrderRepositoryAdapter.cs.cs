using System;
using System.Collections.Generic;
using System.Linq;

namespace Study.LabWork1.Features.Task2;

public sealed class InMemoryOrderRepositoryAdapter : IOrderRepository
{
    private readonly List<Order> _orders = new();

    public void Save(Order order)
    {
        ArgumentNullException.ThrowIfNull(order);

        var existingOrder = _orders.FirstOrDefault(x => x.Id == order.Id);
        if (existingOrder is not null)
        {
            _orders.Remove(existingOrder);
        }

        _orders.Add(order);
    }

    public Order? GetById(int id)
    {
        return _orders.FirstOrDefault(x => x.Id == id);
    }

    public IReadOnlyCollection<Order> GetAll()
    {
        return _orders.AsReadOnly();
    }
}
