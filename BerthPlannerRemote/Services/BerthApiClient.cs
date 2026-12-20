using System.Net.Http.Json;
using System.Text.Json;
using BerthPlannerRemote.Models;

namespace BerthPlannerRemote.Services;

public class ApiException : Exception
{
    public ApiException(string message) : base(message) { }
}

public class BerthApiClient
{
    private readonly HttpClient _http;
    private readonly string _vessels;
    private readonly string _requests;
    private readonly string _berths;

    public BerthApiClient(HttpClient http, IConfiguration config)
    {
        _http = http;
        _vessels = (config["Api:VesselsPath"] ?? "api/vessels").Trim('/');
        _requests = (config["Api:RequestsPath"] ?? "api/requests").Trim('/');
        _berths = (config["Api:BerthsPath"] ?? "api/berths").Trim('/');
    }

    private static string SearchPath(string path, string? search) =>
        string.IsNullOrWhiteSpace(search)
            ? path
            : $"{path}?search={Uri.EscapeDataString(search.Trim())}";

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request)
    {
        try
        {
            var response = await _http.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return response;

            using (response)
            {
                string? apiMessage = null;
                var body = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        using var json = JsonDocument.Parse(body);
                        if (json.RootElement.ValueKind == JsonValueKind.Object)
                        {
                            foreach (var key in new[] { "detail", "message", "error", "title" })
                            {
                                if (json.RootElement.TryGetProperty(key, out var value)
                                    && value.ValueKind == JsonValueKind.String)
                                {
                                    apiMessage = value.GetString();
                                    break;
                                }
                            }
                        }
                        else if (json.RootElement.ValueKind == JsonValueKind.String)
                            apiMessage = json.RootElement.GetString();
                    }
                    catch (JsonException)
                    {
                        if (!body.TrimStart().StartsWith("<"))
                            apiMessage = body;
                    }
                }

                var code = (int)response.StatusCode;
                if (apiMessage?.Length > 250)
                    apiMessage = apiMessage[..250];
                throw new ApiException($"API returned HTTP {code}." +
                    (string.IsNullOrWhiteSpace(apiMessage) ? "" : $" {apiMessage}"));
            }
        }
        catch (HttpRequestException)
        {
            throw new ApiException("Cannot reach the Berth Planner API. Start the main MVC/API project and check Api:BaseUrl.");
        }
        catch (TaskCanceledException)
        {
            throw new ApiException("The API did not respond in time.");
        }
    }

    private async Task<T> GetAsync<T>(string path) where T : class
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        using var response = await SendAsync(request);
        try
        {
            var value = await response.Content.ReadFromJsonAsync<T>();
            return value ?? throw new ApiException("The API returned an empty response.");
        }
        catch (JsonException)
        {
            throw new ApiException("The API response does not match the agreed JSON structure.");
        }
        catch (NotSupportedException)
        {
            throw new ApiException("The API did not return JSON.");
        }
    }

    private async Task WriteAsync(HttpMethod method, string path, object? data = null)
    {
        using var request = new HttpRequestMessage(method, path);
        if (data != null)
            request.Content = JsonContent.Create(data, data.GetType());
        using var response = await SendAsync(request);
    }

    public Task<List<VesselDto>> SearchVesselsAsync(string? search = null) =>
        GetAsync<List<VesselDto>>(SearchPath(_vessels, search));
    public Task<VesselDto> GetVesselAsync(int id) =>
        GetAsync<VesselDto>($"{_vessels}/{id}");
    public Task AddVesselAsync(VesselDto vessel) =>
        WriteAsync(HttpMethod.Post, _vessels, vessel);
    public Task UpdateVesselAsync(int id, VesselDto vessel) =>
        WriteAsync(HttpMethod.Put, $"{_vessels}/{id}", vessel);
    public Task DeleteVesselAsync(int id) =>
        WriteAsync(HttpMethod.Delete, $"{_vessels}/{id}");

    public Task<List<BerthDto>> GetBerthsAsync() =>
        GetAsync<List<BerthDto>>(_berths);
    public Task<List<RequestDto>> SearchRequestsAsync(string? search = null) =>
        GetAsync<List<RequestDto>>(SearchPath(_requests, search));
    public Task<RequestDto> GetRequestAsync(int id) =>
        GetAsync<RequestDto>($"{_requests}/{id}");
    public Task AddRequestAsync(RequestForm form) =>
        WriteAsync(HttpMethod.Post, _requests, form);
    public Task UpdateRequestAsync(int id, RequestForm form) =>
        WriteAsync(HttpMethod.Put, $"{_requests}/{id}", form);
    public Task DeleteRequestAsync(int id) =>
        WriteAsync(HttpMethod.Delete, $"{_requests}/{id}");
}
