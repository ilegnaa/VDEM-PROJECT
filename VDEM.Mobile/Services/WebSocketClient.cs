using Plugin.LocalNotification;
using System.Net.WebSockets;
using System.Threading.Tasks;
using System.Threading;
using System;
using System.Text;
using Newtonsoft.Json;


public class WebSocketClient
{
    private static WebSocketClient _instance;
    private ClientWebSocket _clientWebSocket;
    private readonly string _serverUri;
    private readonly int _reconnectDelay = 5000; // 5 seconds
    private bool _isConnected = false;

    private WebSocketClient(string uri)
    {
        _serverUri = uri;
        _clientWebSocket = new ClientWebSocket();
    }

    public static WebSocketClient GetInstance(string uri)
    {
        if (_instance == null)
        {
            _instance = new WebSocketClient(uri);
        }
        return _instance;
    }

    public async Task ConnectAsync()
    {
        if (_isConnected)
            return; // Prevent duplicate connections

        while (_clientWebSocket.State != WebSocketState.Open)
        {
            try
            {
                _clientWebSocket = new ClientWebSocket();
                await _clientWebSocket.ConnectAsync(new Uri(_serverUri), CancellationToken.None);
                Console.WriteLine("Connected to WebSocket server!");
                _isConnected = true;

                _ = ReceiveMessagesAsync(); // Start listening for messages
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"WebSocket connection failed: {ex.Message}. Retrying in 5 seconds...");
                await Task.Delay(_reconnectDelay);
            }
        }
    }

    public async Task SendMessageAsync(string message)
    {
        if (_clientWebSocket.State == WebSocketState.Open)
        {
            var messageBytes = Encoding.UTF8.GetBytes(message);
            await _clientWebSocket.SendAsync(new ArraySegment<byte>(messageBytes), WebSocketMessageType.Text, true, CancellationToken.None);
        }
        else
        {
            Console.WriteLine("WebSocket connection is not open. Attempting to reconnect...");
            await ConnectAsync();
        }
    }

    private async Task ReceiveMessagesAsync()
    {
        try
        {
            var buffer = new byte[1024 * 4];
            while (_clientWebSocket.State == WebSocketState.Open)
            {
                var result = await _clientWebSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                if (result.MessageType == WebSocketMessageType.Text)
                {
                    var message = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    Console.WriteLine($"Received: {message}");
                    ShowLocalNotification("New Message", message);
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error in ReceiveMessagesAsync: {ex.Message}");
            await Task.Delay(_reconnectDelay);
            await ConnectAsync(); // Attempt to reconnect
        }
    }

    public async Task DisconnectAsync()
    {
        if (_clientWebSocket != null)
        {
            await _clientWebSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closed by client", CancellationToken.None);
            _clientWebSocket.Dispose();
            _isConnected = false;
        }
    }

    private void ShowLocalNotification(string title, string message)
    {
        var notification = new NotificationRequest
        {
            Title = title,
            Description = message,
            NotificationId = 100,
            Schedule = new NotificationRequestSchedule { NotifyTime = DateTime.Now.AddSeconds(1) }
        };
        NotificationCenter.Current.Show(notification);
    }
    private ClientWebSocket _webSocket;
    private CancellationTokenSource _cancellationTokenSource;

    public async Task ConnectWebSocket(string deviceToken)
    {
        try
        {
            _webSocket = new ClientWebSocket();
            _cancellationTokenSource = new CancellationTokenSource();

            var uri = new Uri($"ws://175.100.151.51:80/ws?deviceToken={deviceToken}");
            await _webSocket.ConnectAsync(uri, _cancellationTokenSource.Token);

            Console.WriteLine("WebSocket connected!");

            // Start listening for messages
            _ = ListenForMessagesAsync();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WebSocket connection failed: {ex.Message}");
        }
    }
    private async Task ListenForMessagesAsync()
    {
        try
        {
            var buffer = new byte[1024];
            var messageBuilder = new StringBuilder();

            while (_webSocket.State == WebSocketState.Open)
            {
                WebSocketReceiveResult result;
                do
                {
                    result = await _webSocket.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
                    string messagePart = Encoding.UTF8.GetString(buffer, 0, result.Count);
                    messageBuilder.Append(messagePart);

                } while (!result.EndOfMessage); // Keep reading until the full message is received

                string fullMessage = messageBuilder.ToString();
                messageBuilder.Clear(); // Reset for next message

                Console.WriteLine($"Received WebSocket Message: {fullMessage}");

                // Deserialize the message
                try
                {
                    var notification = JsonConvert.DeserializeObject<NotificationMessage>(fullMessage);

                    if (notification != null)
                    {
                        ShowLocalNotification(notification.Title, notification.Message);
                    }
                }
                catch (JsonException jsonEx)
                {
                    Console.WriteLine($"JSON Parsing Error: {jsonEx.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WebSocket connection failed: {ex.Message}");
        }
    }


    private class NotificationMessage
    {
        public string Title { get; set; }
        public string Message { get; set; }
    }






}
