using BookManagement.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace BookManagement.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly IChatService _chatService;

        public ChatHub(IChatService chatService)
        {
            _chatService = chatService;
        }

        public async Task SendMessage(
            string user,
            string message)
        {
            await Clients.All.SendAsync(
                "ReceiveMessage",
                user,
                message);

            await _chatService
                .SaveBroadcastAsync(user, message);
        }

        public async Task JoinRoom(string roomName)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                roomName);

            await Clients.Group(roomName)
                .SendAsync(
                    "UserJoined",
                    Context.ConnectionId);
        }

        public async Task LeaveRoom(string roomName)
        {
            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                roomName);

            await Clients.Group(roomName)
                .SendAsync(
                    "UserLeft",
                    Context.ConnectionId);
        }

        public async Task SendGroupMessage(
            string room,
            string user,
            string message)
        {
            await Clients.Group(room)
                .SendAsync(
                    "ReceiveGroupMessage",
                    user,
                    message);

            await _chatService
                .SaveGroupMessageAsync(
                    room,
                    user,
                    message);
        }

        public async Task SendPrivateMessage(
            string connectionId,
            string senderEmail,
            string receiverEmail,
            string message)
        {
            await Clients.Client(connectionId)
                .SendAsync(
                    "ReceivePrivateMessage",
                    senderEmail,
                    message);

            await _chatService.SavePrivateMessageAsync(
                senderEmail,
                receiverEmail,
                message);
        }
    }
}
