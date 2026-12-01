using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DotNetInterviewBot.Core.Models
{
    
    public record AskRequest([Required] string Question, List<ChatMessageDTO>? History);
}
