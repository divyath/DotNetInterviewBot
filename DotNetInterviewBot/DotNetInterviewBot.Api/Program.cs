using DotNetInterviewBot.Core.Options;
using DotNetInterviewBot.Core.Services;
using DotNetInterviewBot.Core_.Interface;
using Microsoft.Extensions.Options;
using OllamaSharp;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

//bind chatbot section of appsetings.json to ChatBotOptions class
builder.Services.Configure<ChatBotOptions>(builder.Configuration.GetSection(ChatBotOptions.SectionName));

//Register LLM client (singleton by default)
builder.Services.AddChatClient(serviceProvider=>
{
  ChatBotOptions options = serviceProvider.GetRequiredService<IOptions<ChatBotOptions>>().Value;

    return new OllamaApiClient(new Uri(options.Endpoint), options.ModelName);
}
);


//Register our own service scoped = one objet per HTTP request
builder.Services.AddScoped<IChatService,ChatService>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();
if(app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
