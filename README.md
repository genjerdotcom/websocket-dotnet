# .NET 10 WebSocket Server

A high-performance WebSocket server built using .NET 10.
This project demonstrates a clean and lightweight WebSocket architecture with structured JSON logging, thread-safe connection management, and automatic masking of sensitive data.

---

# Project Structure

```
/
├── Middlewares/
│   └── RequestMiddleware.cs
│       HTTP request logging and body masking middleware
│
├── WebSockets/
│   ├── ConnectionManager.cs
│   │   Manages active WebSocket connections (Singleton)
│   │
│   ├── SocketHandler.cs
│   │   Handles WebSocket communication and broadcast logic
│   │
│   └── WebSocketEndpoints.cs
│       Extension method to map WebSocket routes
│
├── FancyJsonFormatter.cs
│   Custom console log formatter with structured JSON output
│
├── Program.cs
│   Application entry point and service configuration
│
└── README.md
    Project documentation
```

---

# Requirements

* .NET 10 SDK
* Any modern browser (Chrome, Edge, Firefox) for testing

You can download the SDK from:

https://dotnet.microsoft.com

---

# How to Run

Open a terminal in the project root and execute:

```
dotnet restore
dotnet run
```

After the server starts, open the following URL in your browser:

```
http://localhost:5030
```

(or the port displayed in the terminal)

If the server is running correctly, you should see:

```
WebSocket Server is Active!
```

---

# How to Test the WebSocket Connection

1. Open Chrome or Edge.
2. Press F12 to open Developer Tools.
3. Go to the Console tab.

Run the following script:

```javascript
const port = "5030"; // change if your server uses a different port
const token = "MY_SECRET_TOKEN_123";

const socket = new WebSocket(`ws://localhost:${port}/ws?access_token=${token}`);

socket.onopen = () => {
    console.log("Connected to server");

    socket.send(JSON.stringify({
        message: "Hello from Client",
        password: "user_secret_123"
    }));
};

socket.onmessage = (event) => {
    console.log("Message from server:", event.data);
};

socket.onclose = () => {
    console.log("Connection closed");
};

socket.onerror = (error) => {
    console.error("WebSocket error:", error);
};
```

If the connection is successful, the server will receive the message and may broadcast responses to connected clients.

if you cant copy paste the code, pls type following script to console chrome:

```bash
allow pasting
```

---

# Creator

Ginanjar Dwi Putranto
