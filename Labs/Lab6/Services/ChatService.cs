using BookManagement.Models;
using BookManagement.Repositories;

namespace BookManagement.Services
{
    public class ChatService : IChatService
    {
        private readonly IMessageRepository _messageRepo;
        private readonly IUserRepository _userRepo;

        public ChatService(
            IMessageRepository messageRepo,
            IUserRepository userRepo)
        {
            _messageRepo = messageRepo;
            _userRepo = userRepo;
        }

        public async Task SaveBroadcastAsync(
            string user,
            string message)
        {
            var sender = await _userRepo.GetByEmailAsync(user);

            await _messageRepo.SaveMessageAsync(
                new Message
                {
                    SenderId = sender.UserId,
                    MessageBody = message,
                    MessageType = 0,
                    CreatedAt = DateTime.UtcNow
                });
        }

        public async Task SaveGroupMessageAsync(
            string room,
            string user,
            string message)
        {
            var sender = await _userRepo.GetByEmailAsync(user);

            await _messageRepo.SaveMessageAsync(
                new Message
                {
                    SenderId = sender.UserId,
                    RoomName = room,
                    MessageBody = message,
                    MessageType = 1,
                    CreatedAt = DateTime.UtcNow
                });
        }

        public async Task SavePrivateMessageAsync(
            string senderName,
            string receiverName,
            string message)
        {
            var sender =
                await _userRepo.GetByEmailAsync(senderName);

            var receiver =
                await _userRepo.GetByEmailAsync(receiverName);

            await _messageRepo.SaveMessageAsync(
                new Message
                {
                    SenderId = sender.UserId,
                    ReceiverId = receiver.UserId,
                    MessageBody = message,
                    MessageType = 2,
                    CreatedAt = DateTime.UtcNow
                });
        }
    }
}
