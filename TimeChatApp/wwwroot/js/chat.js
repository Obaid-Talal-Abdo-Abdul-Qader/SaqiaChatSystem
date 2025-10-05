"use strict";

// ================== SignalR Hub Connection ==================
let connection = new signalR.HubConnectionBuilder().withUrl("/chathub").build();
let currentRoom = null;  // Stores the currently joined room
const notificationsData = [];  // Stores notifications locally

// ================== DOM Elements ==================
const usernameInput = document.getElementById('username');
const emailInput = document.getElementById('email');
const chatWindow = document.getElementById('chatWindow');
const currentRoomNameElem = document.getElementById('currentRoomName');
const sendBtn = document.getElementById('sendBtn');
const leaveBtn = document.getElementById('leaveRoomBtn');
const messageInput = document.getElementById('messageInput');
const usersList = document.getElementById('usersList');
const roomsList = document.getElementById('roomsList');
const toggleNotificationsBtn = document.getElementById('toggleNotifications');
const notificationBadge = document.getElementById('notificationBadge');
const notificationsList = document.getElementById('notificationsList');
const notificationsContainer = document.getElementById('notificationsContainer');

// ================== Notifications Toggle ==================
// Show/hide notifications container on button click
toggleNotificationsBtn.addEventListener('click', () => {
    if (notificationsContainer.classList.contains('d-none')) {
        notificationsContainer.classList.remove('d-none');
        notificationBadge.classList.add('d-none'); // Hide badge when opened
    } else {
        notificationsContainer.classList.add('d-none');
    }
});

// ================== Start SignalR Connection ==================
async function startConnection() {
    try {
        await connection.start();
        console.log("SignalR Connected.");
    } catch (err) {
        console.error(err);
        setTimeout(startConnection, 5000); // Retry on failure
    }
}
startConnection();

// ================== Page Load UI Animation ==================
window.addEventListener('load', () => {
    terminalSpinner.classList.remove('d-none');
    setTimeout(() => terminalSpinner.classList.add('d-none'), 1200);
});

// ================== Add Notification ==================
function addNotification(text) {
    notificationsData.unshift(text);
    const li = document.createElement('li');
    li.textContent = text;
    li.classList.add("list-group-item");
    notificationsList.prepend(li);
    notificationBadge.classList.remove('d-none'); // Show badge for new notification
}

// ================== Create/Join Room ==================
document.getElementById('createRoomBtn').addEventListener('click', async () => {
    const room = document.getElementById('roomName').value.trim();
    const username = usernameInput.value.trim();
    const email = emailInput.value.trim();

    if (room && username && email) {
        currentRoom = room;
        await connection.invoke("JoinRoom", room, username, email); // SignalR method
        messageInput.disabled = false;
        sendBtn.disabled = false;
        leaveBtn.disabled = false;
        currentRoomNameElem.textContent = `Room: ${room}`;
        chatWindow.innerHTML = ''; // Clear chat on new room
    }
});

// ================== Send Message ==================
sendBtn.addEventListener('click', async () => {
    if (!currentRoom) return;
    const message = messageInput.value.trim();
    const username = usernameInput.value.trim();
    if (message) {
        await connection.invoke("SendMessage", currentRoom, username, message); // SignalR send
        messageInput.value = '';
    }
});

// ================== Leave Room ==================
leaveBtn.addEventListener('click', async () => {
    if (!currentRoom) return;
    await connection.invoke("LeaveRoom", currentRoom); // SignalR leave
    currentRoom = null;
    chatWindow.innerHTML = '';
    currentRoomNameElem.textContent = 'Room: —';
    messageInput.disabled = true;
    sendBtn.disabled = true;
    leaveBtn.disabled = true;
});

// ================== Receive Message ==================
connection.on("ReceiveMessage", (user, message) => {
    const isMe = (user === usernameInput.value.trim());
    const div = document.createElement('div');
    div.className = `chat-message ${isMe ? 'me' : 'other'}`;
    div.innerHTML = `<div class="fw-bold mb-1">${user}</div>${message}`;
    chatWindow.prepend(div);

    // Add notification if message is from another user
    if (!isMe && currentRoom) {
        addNotification(`Message from: ${user}: ${message}`);
    }
});

// ================== Update Users List ==================
connection.on("UpdateUsers", (users) => {
    usersList.innerHTML = "";
    users.forEach(u => {
        const li = document.createElement('li');
        li.className = "list-group-item d-flex flex-column";
        li.innerHTML = `<div><strong>${u.username}</strong></div>
                        <div style="font-size:14px;color:gray;">${u.email}</div>
                        <span class="badge ${u.isOnline ? "bg-success" : "bg-secondary"} mt-1">
                        ${u.isOnline ? "Online" : "Offline"}</span>`;
        usersList.appendChild(li);
    });
});

// ================== Update Rooms List ==================
connection.on("UpdateRooms", (rooms) => {
    roomsList.innerHTML = "";
    rooms.forEach(room => {
        const li = document.createElement('li');
        li.className = "list-group-item list-group-item-action";
        li.textContent = room;
        li.addEventListener('click', () => joinRoom(room));
        roomsList.appendChild(li);
    });
});

// ================== Join Room by Clicking Room ==================
function joinRoom(roomName) {
    document.getElementById('roomName').value = roomName;
    document.getElementById('createRoomBtn').click();
}
