using System;
using System.Collections.ObjectModel;
using System.Threading;
using System.Threading.Tasks;
using Chat.NamesLib;
using Microsoft.AspNetCore.SignalR.Client;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Chat.Client.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private HubConnection? _hubConnection;
    private CancellationTokenSource _cts;
    
    private readonly IObservable<bool> _canExecuteConnect;
    private readonly IObservable<bool> _canExecuteSend;
    
    [Reactive] private string? _ip;
    [Reactive] private int? _port;

    [Reactive] private string? _userName;
    [Reactive] private string? _message;

    public ObservableCollection<string> Messages { get; } = [];

    public MainWindowViewModel()
    {
        _cts = new CancellationTokenSource(TimeSpan.FromSeconds(10));
        
        _canExecuteConnect = this
            .WhenAnyValue(x => x.Ip,
                x => x.Port, 
                (ip, port) => !string.IsNullOrWhiteSpace(ip) && port != null);
        _canExecuteSend = this
            .WhenAnyValue(x => x.Message, 
                x => x.UserName, 
                (message, userName) => !string.IsNullOrWhiteSpace(message) && 
                                       !string.IsNullOrWhiteSpace(userName));
    }

    [ReactiveCommand(CanExecute = nameof(_canExecuteConnect))]
    private async Task Connect(CancellationToken token)
    {
        if (_hubConnection != null) return;
        
        var url = $"http://{_ip}:{_port}/chat";
        _hubConnection = new HubConnectionBuilder()
            .WithUrl(url)
            .Build();
        
        _hubConnection.On<string, string>(Names.ReceiveMessage, (user, message) =>
                {
                    Messages.Add($"{user}: {message}");
                });
        
        await _hubConnection.StartAsync(token);
        
        Messages.Add("Connected");
    }

    [ReactiveCommand(CanExecute = nameof(_canExecuteSend))]
    private async Task Send(CancellationToken token)
    {
        if (_hubConnection == null) return;
        
        await _hubConnection.SendAsync(Names.SendMessage, _userName, _message, token);
    }
}