using Microsoft.AspNetCore.SignalR;
using PaaPinden.Data;
using PaaPinden.Models;

namespace PaaPinden
{
    public class CommentHub : Hub
    {
        public async Task SendMessage(Comment comment)
        {
            await Clients.All.SendAsync("ReceiveMessage", comment);
        }
    }
}
