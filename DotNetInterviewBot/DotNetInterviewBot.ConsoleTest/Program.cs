using Microsoft.Extensions.AI;
using OllamaSharp;

var httpClient = new HttpClient
{
    BaseAddress = new Uri("http://localhost:11434/"),
    Timeout = TimeSpan.FromMinutes(5)
};

IChatClient chatClient = new OllamaApiClient(httpClient, "llama3.2");

// static question Answer testing

//Console.WriteLine("What is dependency injection in .NET? Answer in 3 lines.");
//ChatResponse response = await chatClient.GetResponseAsync("What is dependency injection in .NET? Answer in 3 lines."); // sends request to Ollama API and wait for answer
//Console.WriteLine(response.Text);


// Dynamic question Answer testing

//List<ChatMessage> messages = new List<ChatMessage>();

Console.WriteLine("Ask a question to the model (type 'exit' to quit):");

List<ChatMessage> history =
    [
       new ChatMessage(ChatRole.System, "You are a helpful assistant that only answers .NET related questions. If the question is not related to .NET, politely decline to answer."),
        ];
// ChatRole.System : instructions that set the behavior of the model. like answer only .net questions.

Console.WriteLine("You can ask questions about .NET, C#, ASP.NET, Entity Framework, and other related topics.");
while (true)
{
    Console.Write("> ");
    string? userInput = Console.ReadLine();


    if (string.IsNullOrWhiteSpace(userInput))
    {
        Console.WriteLine("Please enter a valid question.");
        continue;
    }

    if (string.Equals(userInput, "exit", StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
    // messages.Add(new ChatMessage(ChatRole.User, userInput)); // chatRole.user give answer for any question user will enter


    history.Add(new ChatMessage(ChatRole.User, userInput)); // chatRole.user give answer for any question user will enter
    ChatResponse response = await chatClient.GetResponseAsync(history);
    Console.WriteLine(" Bot :");

    var fullReply = new System.Text.StringBuilder();

    await foreach (ChatResponseUpdate update in chatClient.GetStreamingResponseAsync(history))
    {
        Console.Write(update.Text);
        fullReply.Append(update.Text);
    }

    Console.WriteLine();

    history.Add(new ChatMessage(ChatRole.Assistant, fullReply.ToString()));

   // history.Add(new ChatMessage(ChatRole.Assistant, response.Text));
}

