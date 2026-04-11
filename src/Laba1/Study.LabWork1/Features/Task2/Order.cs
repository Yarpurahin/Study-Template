namespace Study.LabWork1.Features.Task2;

public sealed class Order
{
    public int Id { get; }
    public string CustomerName { get; }
    public string ProductName { get; }
    public decimal TotalAmount { get; }

    public Order(int id, string customerName, string productName, decimal totalAmount)
    {
        Id = id;
        CustomerName = customerName;
        ProductName = productName;
        TotalAmount = totalAmount;
    }

    public override string ToString()
    {
        return $"Order(Id={Id}, CustomerName={CustomerName}, ProductName={ProductName}, TotalAmount={TotalAmount})";
    }
}
