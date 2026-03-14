public static class WebSocketEndpoints
{
    public static void MapWebSocketEndpoints(this IEndpointRouteBuilder endpoints)
    {
        endpoints.Map("/ws", async (HttpContext context, SocketHandler handler) =>
        {
            if (!context.WebSockets.IsWebSocketRequest)
            {
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                return;
            }

            // Validasi Token
            var token = context.Request.Query["access_token"].ToString();
            if (string.IsNullOrEmpty(token))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return;
            }

            // Logic pengambilan UserId (bisa dipindah ke service lain jika makin rumit)
            var userId = $"User_{token.Substring(0, Math.Min(token.Length, 5))}";

            using var webSocket = await context.WebSockets.AcceptWebSocketAsync();
            await handler.Handle(context, webSocket, userId);
        });
    }
}