using AiAssistant.Cli.Services;

namespace AiAssistant.Cli;

public class App
{
    private readonly ChatClient _chatClient;

    public App(ChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task RunAsync()
    {
        Console.WriteLine("Simple AI Assistant. Type 'exit' to quit.");

        while (true)
        {
            Console.Write("You: ");
            var input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) || input.Equals("exit", StringComparison.OrdinalIgnoreCase))
                break;

            try
            {
                var response = await _chatClient.SendAsync(input);
                Console.WriteLine($"AI: {response}\n");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
            }
        }
    }
}
