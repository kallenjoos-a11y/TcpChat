using System.Net.Sockets;
using TcpChat.Shared;
using TcpClient client = new TcpClient();

Console.WriteLine("Connecting to server...");

client.Connect("127.0.0.1", 5050);
Console.WriteLine("Connected successfully!");

using NetworkStream stream = client.GetStream();

Task receiveTask = ReceiveMessageAsync(stream);

while (true)
{
    string? input = Console.ReadLine();

    if (input is null)
    {
        break;
    }

    await MessageProtocol.SendMessageAsync(stream, input);

    if (string.Equals(
        input,
        "exit",
        StringComparison.OrdinalIgnoreCase))
    {
        break;
    }
}

await receiveTask;

static async Task ReceiveMessageAsync(NetworkStream stream)
{
    try
    {
        while (true)
        {
            string message = await MessageProtocol.ReceiveMessageAsync(stream);

            Console.WriteLine(message);
        }
    } catch (EndOfStreamException)
    {
        Console.WriteLine("Connection closed.");
    }
}



