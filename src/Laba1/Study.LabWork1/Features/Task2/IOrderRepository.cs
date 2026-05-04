using System.Collections.Generic;

namespace Study.LabWork1.Features.Task2;

public interface IOrderRepository
{
    void Save(Order order);
    Order? GetById(int id);
    IReadOnlyCollection<Order> GetAll();
}
