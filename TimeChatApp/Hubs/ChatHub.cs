using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TimeChatApp.Hubs
{
    // ================== SignalR Hub ==================
    // This Hub manages real-time chat functionality:
    // - Tracks connected users
    // - Handles joining/leaving rooms
    // - Sends and receives messages
    public class ChatHub : Hub
    {
        // ================== Connected Users ==================
        // Stores active users with connectionId as key
        // Each user has Username and Email
        private static Dictionary<string, (string Username, string Email)> ConnectedUsers
            = new Dictionary<string, (string, string)>();

        // ================== Chat Rooms ==================
        // Keeps track of all available chat rooms
        private static HashSet<string> AvailableRooms = new HashSet<string>();

        // ================== On Connected ==================
        // When a new client connects, send them the current users and rooms
        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("UpdateUsers", GetUsersList());
            await Clients.Caller.SendAsync("UpdateRooms", GetRoomsList());

            await base.OnConnectedAsync();
        }

        // ================== On Disconnected ==================
        // When a client disconnects, remove them from the user list
        // and update all clients with the new user list
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            if (ConnectedUsers.ContainsKey(Context.ConnectionId))
            {
                ConnectedUsers.Remove(Context.ConnectionId);
                await Clients.All.SendAsync("UpdateUsers", GetUsersList());
            }
            await base.OnDisconnectedAsync(exception);
        }

        // ================== Join Room ==================
        // Adds a user to a room, updates lists, and notifies the group
        public async Task JoinRoom(string roomName, string username, string email)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, roomName);
            ConnectedUsers[Context.ConnectionId] = (username, email);

            AvailableRooms.Add(roomName);

            await Clients.Group(roomName).SendAsync("ReceiveMessage", "order", $"{username} Join the room.");

            await Clients.All.SendAsync("UpdateUsers", GetUsersList());
            await Clients.All.SendAsync("UpdateRooms", GetRoomsList());
        }

        // ================== Leave Room ==================
        // Removes a user from a room and notifies others
        public async Task LeaveRoom(string roomName)
        {
            if (ConnectedUsers.ContainsKey(Context.ConnectionId))
            {
                string username = ConnectedUsers[Context.ConnectionId].Username;
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, roomName);
                await Clients.Group(roomName).SendAsync("ReceiveMessage", "order", $"{username} Leave the room.");

                ConnectedUsers.Remove(Context.ConnectionId);
                await Clients.All.SendAsync("UpdateUsers", GetUsersList());
            }
        }

        // ================== Send Message ==================
        // Broadcasts a message to all users in a specific room
        public async Task SendMessage(string roomName, string username, string message)
        {
            await Clients.Group(roomName).SendAsync("ReceiveMessage", username, message);
        }

        // ================== Get Users List ==================
        // Returns a list of connected users with online status
        private List<object> GetUsersList()
        {
            return ConnectedUsers.Values
                .Select(u => new { username = u.Username, email = u.Email, isOnline = true })
                .Cast<object>()
                .ToList();
        }

        // ================== Get Rooms List ==================
        // Returns all active chat rooms
        private List<string> GetRoomsList()
        {
            return AvailableRooms.ToList();
        }
    }
}
