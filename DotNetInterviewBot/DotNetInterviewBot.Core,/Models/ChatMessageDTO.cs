using Microsoft.Extensions.AI;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetInterviewBot.Core.Models
{
    
    public record ChatMessageDTO(ChatRole Role, string Content);
}
