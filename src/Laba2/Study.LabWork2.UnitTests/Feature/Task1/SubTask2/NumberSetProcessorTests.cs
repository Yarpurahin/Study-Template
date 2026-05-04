using Study.LabWork2.Feature.Task1.SubTask2;
using Xunit;

namespace Study.LabWork2.UnitTests.Feature.Task1.SubTask2;

using Assert = Xunit.Assert;
public sealed class NumberSetProcessorTests
{
    [Fact]
    public void Process_CreatesFifteenResults()
    {
        string filePath = Path.Combine(Path.GetTempPath(), $"number_sets_{Guid.NewGuid()}.txt");
        var processor = new NumberSetProcessor(3, filePath);

        processor.Process();

        var result = processor.GetResult();

        Assert.Equal(15, result.ProcessedSetsCount);
        Assert.Equal(15, result.Results.Count);
    }

    [Fact]
    public void Process_WithGeneratedPack_ReturnsPositiveTotalSum()
    {
        string filePath = Path.Combine(Path.GetTempPath(), $"number_sets_{Guid.NewGuid()}.txt");
        var processor = new NumberSetProcessor(3, filePath);

        processor.Process();

        var result = processor.GetResult();

        Assert.True(result.TotalSum > 0);
    }

    [Fact]
    public void Process_ResultTotalEqualsSumOfAllEntries()
    {
        string filePath = Path.Combine(Path.GetTempPath(), $"number_sets_{Guid.NewGuid()}.txt");
        var processor = new NumberSetProcessor(3, filePath);

        processor.Process();

        var result = processor.GetResult();

        Assert.Equal(result.Results.Sum(entry => entry.Sum), result.TotalSum);
    }
}
