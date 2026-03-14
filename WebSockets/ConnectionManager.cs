using System.Collections.Concurrent;
using System.Net.WebSockets;

public class ConnectionManager
{
    private ConcurrentDictionary<string, WebSocket> _sockets = new();
    public void Add(string id, WebSocket ws) => _sockets.TryAdd(id, ws);
    public async Task Remove(string id) {
        if (_sockets.TryRemove(id, out var ws)) 
            await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed", CancellationToken.None);
    }
    public ConcurrentDictionary<string, WebSocket> GetAll() => _sockets;
}