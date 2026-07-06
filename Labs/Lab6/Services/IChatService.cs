namespace BookManagement.Services
{
    public interface IChatService
    {
        Task SaveBroadcastAsync(string user, string message);

        Task SaveGroupMessageAsync(
            string room,
            string user,
            string message);

        Task SavePrivateMessageAsync(
            string sender,
            string receiver,
            string message);
    }
}
