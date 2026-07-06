using BookManagement.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace BookManagement.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly IMessageRepository _repo;

        public ChatController(IMessageRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("history")]
        public async Task<IActionResult> History()
        {
            return Ok(
                await _repo.GetHistoryAsync());
        }

        [HttpGet("room/{room}")]
        public async Task<IActionResult> RoomHistory(
            string room)
        {
            return Ok(
                await _repo.GetRoomHistoryAsync(room));
        }
    }
}
