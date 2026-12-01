using DotNetInterviewBot.Core.Models;
using DotNetInterviewBot.Core_.Interface;
using Microsoft.AspNetCore.Mvc;

namespace DotNetInterviewBot.Api.Controllers
{
   
        [ApiController]
        [Route("api/[controller]")]
        public class ChatController : ControllerBase
        {
            private readonly IChatService _chatService;
            public ChatController(IChatService chatService)
            {
                _chatService = chatService;
            }
            [HttpPost("ask")]
            public async Task<ActionResult<AskResponse>> Ask(AskRequest request, CancellationToken cancellationToken)
            {
                string reply = await _chatService.AskAsync(request, cancellationToken);
                return Ok(new AskResponse(reply));
            }
        }
    
}
