public sealed class ClientManager
{
    private readonly List<ClientSession> _clients = new();
    private readonly object _clientsLock = new();

    public void AddClient(ClientSession session)
    {
        lock (_clientsLock)
        {
            _clients.Add(session);
        }
    }

    public void RemoveClient(ClientSession session)
    {
        lock (_clientsLock)
        {
            _clients.Remove(session);
        }
    }

    public async Task BroadcastAsync(string message)
    {
        ClientSession[] sessions;
        lock(_clientsLock){
            sessions = _clients.ToArray();
        }

        foreach(ClientSession client in sessions)
        {
            await client.SendAsync(message);
        }
    }
}