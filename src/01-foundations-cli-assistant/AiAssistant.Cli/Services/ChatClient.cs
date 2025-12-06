using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using AiAssistant.Cli.Configuration;
using AiAssistant.Cli.Models;
using Microsoft.Extensions.Options;

namespace AiAssistant.Cli.Services;

public class ChatClient
{
    private readonly HttpClient _httpClient;
    private readonly AppSettings _settings;

    public ChatClient(IOptions<AppSettings> options)
    {
        _settings = options.Value;
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://api.openai.com/v1/")
        };
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _settings.OpenAiApiKey);
    }

    public async Task<string> SendAsync(string userMessage, CancellationToken ct = default)
    {
        var payload = new
        {
            model = _settings.OpenAiModel,
            messages = new[]
            {
                new { role = "user", content = userMessage }
            }
        };

        using var response = await _httpClient.PostAsJsonAsync("chat/completions", payload, ct);
        response.EnsureSuccessStatusCode();

        using var stream = await response.Content.ReadAsStreamAsync(ct);
        using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        var content = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();
            
        var totalTokens = doc.RootElement
            .GetProperty("usage")
            .GetProperty("total_tokens")
            .GetInt32();
Console.WriteLine($"[INFO] Total tokens used: {totalTokens}");


        return content ?? string.Empty;
    }
}
