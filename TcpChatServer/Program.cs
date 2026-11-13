using System.Net;
using System.Net.Sockets;
using TcpChat.Shared;

const int serverPort = 5050;

TcpListener listener = new TcpListener(IPAddress.Loopback, serverPort);

listener.Start();

Console.WriteLine($"Server started on port {serverPort}");
Console.WriteLine("Waiting for a client...");

List<Task> activeClients = new();
ClientManager clientManager = new();

while (true)
{
    TcpClient client = await listener.AcceptTcpClientAsync();

    ClientSession session = new(client);

    clientManager.AddClient(session);

    Task clientTask = HandleClientAsync(client, session, clientManager);

    activeClients.Add(clientTask);

    foreach (Task task in activeClients.Where(t => t.IsFaulted))
    {
        Console.WriteLine($"Client task failed: {task.Exception}");
    }

    activeClients.RemoveAll(task => task.IsCompleted);
}

static async Task HandleClientAsync(TcpClient client, ClientSession session, ClientManager manager)
{
    using (client){
        using NetworkStream stream = client.GetStream();

        try{
            while (true)
            {
                Task<string> task = MessageProtocol.ReceiveMessageAsync(stream);

                string message = await task;

                Console.WriteLine(message);

                string responseMessage = "Server received your message!";
                
                if (string.Equals(message, "exit", StringComparison.OrdinalIgnoreCase))
                {
                    responseMessage = "Disconnected.";
                    await session.SendAsync(responseMessage);
                    break;
                } else if (message.StartsWith(
                    "broadcast ",
                    StringComparison.OrdinalIgnoreCase))
                {
                    string broadcastMessage = message["broadcast ".Length..];

                    await manager.BroadcastAsync(broadcastMessage);
                }

                await session.SendAsync(responseMessage);
            }
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine("Client disconnected unexpectedly");
        }
        finally
        {
            manager.RemoveClient(session);

            Console.WriteLine("Client removed from active connections.");
        }
    }
}