using System.Diagnostics;
using System.Text.Json;
using Study.LabWork2.Abstractions.Feature.Task2;
using Study.LabWork2.Abstractions.Feature.Task2.DtoModels;

namespace Study.LabWork2.Feature.Task2;

public sealed class AsynchronousServerRequestApp : IServerRequestApp
{
    public ExecutionResultDto<TResponse> ExecuteRequests<TResponse>(ServerConfigDto[] servers)
    {
        return ExecuteRequestsAsync<TResponse>(servers).GetAwaiter().GetResult();
    }

    public string GetVersion()
    {
        return "Asynchronous";
    }

    private async Task<ExecutionResultDto<TResponse>> ExecuteRequestsAsync<TResponse>(ServerConfigDto[] servers)
    {
        ValidateServers(servers);

        var stopwatch = Stopwatch.StartNew();

        using var httpClient = new HttpClient();

        Task<RequestResult<TResponse>>[] tasks = servers
            .Select(server => ExecuteSingleRequestAsync<TResponse>(httpClient, server))
            .ToArray();

        RequestResult<TResponse>[] results = await Task.WhenAll(tasks);

        stopwatch.Stop();

        var responses = new List<TResponse>();
        int successfulRequests = 0;
        int failedRequests = 0;

        foreach (RequestResult<TResponse> result in results)
        {
            if (result.IsSuccess && result.Response != null)
            {
                responses.Add(result.Response);
                successfulRequests++;
            }
            else
            {
                failedRequests++;
            }
        }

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

    private static async Task<RequestResult<TResponse>> ExecuteSingleRequestAsync<TResponse>(
        HttpClient httpClient,
        ServerConfigDto server)
    {
        try
        {
            Console.WriteLine($"Async request: {server.Url}");

            using HttpResponseMessage response = await httpClient.GetAsync(server.Url);
            string json = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"Error: {(int)response.StatusCode} {response.ReasonPhrase}");
                Console.WriteLine(json);

                return RequestResult<TResponse>.Fail();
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

            return RequestResult<TResponse>.Success(deserializedResponse);
        }
        catch (Exception exception)
        {
            Console.WriteLine($"Error {server.Url}: {exception.Message}");
            return RequestResult<TResponse>.Fail();
        }
    }

    private static void ValidateServers(ServerConfigDto[] servers)
    {
        if (servers == null || servers.Length == 0)
        {
            throw new ArgumentException("Error: empty servers lit.");
        }

        foreach (ServerConfigDto server in servers)
        {
            if (!server.IsValid())
            {
                throw new ArgumentException($"Server error: {server}");
            }
        }
    }

    private sealed class RequestResult<TResponse>
    {
        public bool IsSuccess { get; private init; }

        public TResponse? Response { get; private init; }

        public static RequestResult<TResponse> Success(TResponse response)
        {
            return new RequestResult<TResponse>
            {
                IsSuccess = true,
                Response = response
            };
        }

        public static RequestResult<TResponse> Fail()
        {
            return new RequestResult<TResponse>
            {
                IsSuccess = false,
                Response = default
            };
        }
    }
}
