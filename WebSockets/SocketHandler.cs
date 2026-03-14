using System.Net.WebSockets;
using System.Text;

public class SocketHandler
{
    private readonly ConnectionManager _manager;
    private readonly ILogger<SocketHandler> _logger;

    public SocketHandler(ConnectionManager manager, ILogger<SocketHandler> logger)
    {
        _manager = manager;
        _logger = logger;
    }

    public async Task Handle(HttpContext context, WebSocket ws, string userId)
    {
        _manager.Add(userId, ws);
        Console.WriteLine($"Userrr ID {userId} ");
        _logger.LogInformation("User {UserId} connected to Socket", userId);

        var buffer = new byte[1024 * 4];
        try {
            while (ws.State == WebSocketState.Open) {
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                if (result.MessageType == WebSocketMessageType.Close) break;

                var msg = Encoding.UTF8.GetString(buffer, 0, result.Count);
                _logger.LogDebug("Msg from {UserId}: {Msg}", userId, msg);
                
                // Broadcast
                var response = Encoding.UTF8.GetBytes($"Broadcast: {msg}");
                foreach (var s in _manager.GetAll().Values)
                    await s.SendAsync(new ArraySegment<byte>(response), WebSocketMessageType.Text, true, CancellationToken.None);
            }
        } finally {
            await _manager.Remove(userId);
            _logger.LogWarning("User {UserId} disconnected", userId);
        }
    }
}