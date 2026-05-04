using Study.LabWork2.Feature.Task1.SubTask1;
using Xunit;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask1;

using Assert = Xunit.Assert;
public sealed class SemaphoreServiceTests
{
    [Fact]
    public void CountPrimes_FromOneToTenThousand_Returns1229()
    {
        var service = new SemaphoreService();

        var result = service.CountPrimes(1, 10_000, 4);

        Assert.Equal(1229, result.PrimeCount);
        Assert.Equal(4, result.ThreadCount);
        Assert.Equal("Semaphore", result.SynchronizationType);
    }

    [Fact]
    public void CountPrimes_FromOneToTen_ReturnsFour()
    {
        var service = new SemaphoreService();

        var result = service.CountPrimes(1, 10, 2);

        Assert.Equal(4, result.PrimeCount);
        Assert.Equal(new[] { 2, 3, 5, 7 }, result.FoundPrimes);
    }
}
