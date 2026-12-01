using DotNetInterviewBot.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DotNetInterviewBot.Core_.Interface
{
    public interface IChatService
    {
        Task<string> AskAsync(AskRequest request,CancellationToken cancellationToken=default);
    }
}
