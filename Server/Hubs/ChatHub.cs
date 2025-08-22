using Microsoft.AspNetCore.SignalR;
using System.Reflection;

namespace BlazorChatSignalR.Server.Hubs
{
    public class ChatHub:Hub
    {
        private static Dictionary<string, string> Users = new Dictionary<string, string>();
        public override async Task OnConnectedAsync()
        {
            string sender = Context.GetHttpContext().Request.Query["sender"];
            Users.Add(Context.ConnectionId, sender);
            await AddMessageToChat(sender, string.Empty, string.Empty, $"{sender} joined the party!");
            await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            string sender = Context.GetHttpContext().Request.Query["sender"];
            string username = Users.FirstOrDefault(u => u.Key == Context.ConnectionId).Value;
            await AddMessageToChat(sender, string.Empty, string.Empty, $"{sender} left the party!");
        }
        public async Task AddMessageToChat(string sender,string reciever,string msgTitle,string msgBody)
        {
            await Clients.All.SendAsync("GetThatMessageDude", sender, reciever, msgTitle, msgBody);
        }
    }
}
