using BookManagement.Models;

namespace BookManagement.Repositories
{
    public interface IMessageRepository
    {
        Task SaveMessageAsync(Message message);

        Task<List<Message>> GetHistoryAsync();

        Task<List<Message>> GetRoomHistoryAsync(string room);
    }
}
