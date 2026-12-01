using DotNetInterviewBot.Core.Models;
using DotNetInterviewBot.Core.Options;
using DotNetInterviewBot.Core_.Interface;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetInterviewBot.Core.Services
{
    public class ChatService : IChatService
    {

        private readonly IChatClient _chatClient;
        private readonly ChatBotOptions _options;

        public ChatService(IChatClient chatClient, IOptions<ChatBotOptions> options)
        {
            _chatClient = chatClient;
            _options = options.Value;
        }

        public async Task<string> AskAsync(AskRequest request, CancellationToken cancellationToken = default)
        {
            List<ChatMessage> messages = [new ChatMessage(ChatRole.System, _options.SystemPrompt)];

            foreach (ChatMessageDTO item in request.History ?? [])
            {
                if (item.Role == ChatRole.User || item.Role == ChatRole.Assistant)
                {
                    messages.Add(new ChatMessage(item.Role, item.Content));
                }
            }

            messages.Add(new ChatMessage(ChatRole.User, request.Question));

            ChatResponse response = await _chatClient.GetResponseAsync(
                messages,
                cancellationToken: cancellationToken);
            return response.Text;
        }

    }
}
