using System.Threading.Tasks;
using Chat.NamesLib;
using Microsoft.AspNetCore.SignalR;
using NLog;
using NLog.Web;

namespace Chat.Server;

public class ChatHub : Hub
{
    private readonly Logger _logger;
    public ChatHub()
    {
        _logger = LogManager
            .Setup()
            .LoadConfigurationFromAppSettings()
            .GetCurrentClassLogger();
    }
    
    public async Task SendMessage(string userName,string message)
    {
        _logger.Info($"{userName} прислал сообщение: {message}");
        await Clients.Others.SendAsync(Names.ReceiveMessage, userName, message);
    }
}