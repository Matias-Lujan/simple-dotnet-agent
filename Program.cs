using Microsoft.Extensions.Configuration;
using PrimerAgenteReal.Models;
using PrimerAgenteReal.Services;

var config = new ConfigurationBuilder()
    .AddUserSecrets<Program>()
    .Build();

var apiKey = config["Gemini:ApiKey"];

if (string.IsNullOrEmpty(apiKey))
{
    Console.WriteLine("Gemini API key not found. Please set it in user secrets.");
    return;
}

const string model = "gemini-2.5-flash";

var systemInstruction = """
Sos un asistente técnico en .NET.
Respondé breve, claro y concreto.
Mantené el foco en resolver lo pedido.
No des teoría innecesaria.
""";

var history = new List<ChatMessage>();

using var httpClient = new HttpClient();
var llmService = new LlmService(httpClient, apiKey, model);

while (true)
{
    Console.Write("Yo: ");
    var userInput = Console.ReadLine();

    if (string.IsNullOrWhiteSpace(userInput))
    {
        Console.WriteLine("Enter a message or type 'exit' to quit.");
        continue;
    }

    if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Bye");
        break;
    }

    history.Add(new ChatMessage("user", userInput));

    var agentResponse = await llmService.GetAgentResponseAsync(systemInstruction, history);

    Console.WriteLine($"Agente: {agentResponse}");
    Console.WriteLine();

    history.Add(new ChatMessage("assistant", agentResponse));
}