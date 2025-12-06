namespace AiAssistant.Cli.Configuration;

public class AppSettings
{
    public string OpenAiApiKey { get; set; } = string.Empty;
    public string OpenAiModel { get; set; } = "gpt-4.1-mini";
    public string? OpenAiEndpoint { get; set; } // for Azure, if you use it
}
