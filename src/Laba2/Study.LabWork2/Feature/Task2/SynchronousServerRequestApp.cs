using System.Diagnostics;
using System.Text.Json;
using Study.LabWork2.Abstractions.Feature.Task2;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;

namespace Study.LabWork2.Feature.Task2;

public sealed class SynchronousServerRequestApp : IServerRequestApp
{
    public ExecutionResultDto<TResponse> ExecuteRequests<TResponse>(ServerConfigDto[] servers)
    {
        ValidateServers(servers);

        var responses = new List<TResponse>();
        int successfulRequests = 0;
        int failedRequests = 0;

        var stopwatch = Stopwatch.StartNew();

        using var httpClient = new HttpClient();

        foreach (ServerConfigDto server in servers)
        {
            try
            {
                Console.WriteLine($"Sync request: {server.Url}");

                using HttpResponseMessage response = httpClient
                    .GetAsync(server.Url)
                    .GetAwaiter()
                    .GetResult();

                string json = response.Content
                    .ReadAsStringAsync()
                    .GetAwaiter()
                    .GetResult();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {(int)response.StatusCode} {response.ReasonPhrase}");
                    Console.WriteLine(json);

                    failedRequests++;
                    break;
                }

                Console.WriteLine(json);

                TResponse? deserializedResponse = JsonSerializer.Deserialize<TResponse>(
                    json,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (deserializedResponse == null)
                {
                    throw new InvalidOperationException("JSON parsing error.");
                }

                responses.Add(deserializedResponse);
                successfulRequests++;
            }
            catch (Exception exception)
            {
                Console.WriteLine($"Error {server.Url}: {exception.Message}");
                failedRequests++;
                break;
            }
        }

        stopwatch.Stop();

        Console.WriteLine($"Total execution time: {stopwatch.Elapsed}");

        return new ExecutionResultDto<TResponse>
        {
            Responses = responses,
            TotalExecutionTime = stopwatch.Elapsed,
            SuccessfulRequests = successfulRequests,
            FailedRequests = failedRequests,
            Version = GetVersion()
        };
    }

    public string GetVersion()
    {
        return "Synchronous";
    }

    private static void ValidateServers(ServerConfigDto[] servers)
    {
        if (servers == null || servers.Length == 0)
        {
            throw new ArgumentException("Error: empty servers list.");
        }

        foreach (ServerConfigDto server in servers)
        {
            if (!server.IsValid())
            {
                throw new ArgumentException($"Error: {server}");
            }
        }
    }
}
