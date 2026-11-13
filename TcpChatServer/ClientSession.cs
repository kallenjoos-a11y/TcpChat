using System.Net.Sockets;
using TcpChat.Shared;

public class ClientSession
{
    public TcpClient Client { get; }
    private readonly SemaphoreSlim _sendLock = new(1, 1);
    
    public ClientSession(TcpClient client)
    {
        Client = client;
    }

    public async Task SendAsync(string message)
    {
        await _sendLock.WaitAsync();

        try
        {
            await MessageProtocol.SendMessageAsync(
                Client.GetStream(),
                message
            );
        }
        finally
        {
            _sendLock.Release();
        }
    }
}