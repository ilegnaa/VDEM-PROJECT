using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.WebSockets;
using System.Text;
using System.Threading.Tasks;

namespace VDEM.Lib.BusinessLogic.WebSocketService
{
    public interface IWebSocketService
    {
        Task SendMessageAsync(string connectionId, string message);
        Task BroadcastMessageAsync(string message);
        Task NotifyMultipleClientsAsync(List<string> clientGuids,string title, string message);
        void AddConnection(string connectionId, WebSocket socket);
        void RemoveConnection(string connectionId);


    }
}
