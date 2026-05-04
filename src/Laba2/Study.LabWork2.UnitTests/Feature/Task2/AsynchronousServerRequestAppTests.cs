using System.Text.Json;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;
using Study.LabWork2.Feature.Task2;
using Xunit;
using Assert = Xunit.Assert;

namespace Study.LabWork2.UnitTests.Feature.Task2;

public sealed class AsynchronousServerRequestAppTests
{
    [Fact]
    public void ExecuteRequests_WithThreeCorrectServers_ReturnsThreeSuccessfulRequests()
    {
        var app = new AsynchronousServerRequestApp();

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
                Url = "https://jsonplaceholder.typicode.com/posts/2"
            },
            new ServerConfigDto
            {
                Name = "Post 3",
                Url = "https://jsonplaceholder.typicode.com/posts/3"
            }
        };

        ExecutionResultDto<JsonElement> result = app.ExecuteRequests<JsonElement>(servers);

        Assert.Equal("Asynchronous", result.Version);
        Assert.Equal(3, result.SuccessfulRequests);
        Assert.Equal(0, result.FailedRequests);
        Assert.Equal(3, result.Responses.Count);
        Assert.True(result.TotalExecutionTime > TimeSpan.Zero);
    }

    [Fact]
    public void ExecuteRequests_WithIncorrectServer_ReturnsFailedRequest()
    {
        var app = new AsynchronousServerRequestApp();

        ServerConfigDto[] servers =
        {
            new ServerConfigDto
            {
                Name = "Post 1",
                Url = "https://jsonplaceholder.typicode.com/posts/1"
            },
            new ServerConfigDto
            {
                Name = "Incorrect server",
                Url = "https://jsonplaceholder.typicode.com/incorrect-url"
            },
            new ServerConfigDto
            {
                Name = "Post 3",
                Url = "https://jsonplaceholder.typicode.com/posts/3"
            }
        };

        ExecutionResultDto<JsonElement> result = app.ExecuteRequests<JsonElement>(servers);

        Assert.Equal("Asynchronous", result.Version);
        Assert.Equal(2, result.SuccessfulRequests);
        Assert.Equal(1, result.FailedRequests);
        Assert.Equal(2, result.Responses.Count);
        Assert.True(result.TotalExecutionTime > TimeSpan.Zero);
    }

    [Fact]
    public void ExecuteRequests_WithEmptyServersArray_ThrowsArgumentException()
    {
        var app = new AsynchronousServerRequestApp();

        ServerConfigDto[] servers = Array.Empty<ServerConfigDto>();

        Assert.Throws<ArgumentException>(() => app.ExecuteRequests<JsonElement>(servers));
    }
}
