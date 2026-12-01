using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetInterviewBot.Core.Options
{
    public class ChatBotOptions
    {

        public const string SectionName = "ChatBot";
        public string ModelName { get; set; } = "llama3.2";
        public string Endpoint { get; set; } = "http://localhost:11434/";
        public string SystemPrompt { get; set; } = string.Empty;
    }
}
