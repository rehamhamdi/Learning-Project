using Microsoft.AspNetCore.SignalR;

namespace WebApplication1.Hubs
{
    public class ChatHub :Hub
    {
        public async Task SendMessage(string name, string msg)
        {
            // Broadcast to all connected clients
            await Clients.All.SendAsync("RecieveMessage", name, msg);
        }
    }
}
