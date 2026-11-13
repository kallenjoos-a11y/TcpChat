using System.Net.Sockets;
using System.Buffers.Binary;
using System.Text;

namespace TcpChat.Shared;

public static class MessageProtocol
{
    public const int MaxMessageSize = 4096;
    public static async Task SendMessageAsync(NetworkStream stream, string message)
    {
        byte[] data = Encoding.UTF8.GetBytes(message);

        if (data.Length > MaxMessageSize)
        throw new InvalidOperationException("Message too large");

        byte[] header = new byte[4];

        BinaryPrimitives.WriteUInt32BigEndian(
            header,
            (uint)data.Length
        );

        await stream.WriteAsync(header);
        await stream.WriteAsync(data);
    }

    public static async Task<string> ReceiveMessageAsync(NetworkStream stream)
    {
        byte[] header = new byte[4];

        await stream.ReadExactlyAsync(header);

        uint messageLength =
            BinaryPrimitives.ReadUInt32BigEndian(header);

        if (messageLength > MaxMessageSize)
        {
            throw new InvalidDataException(
                $"Message exceeds {MaxMessageSize} bytes."
            );
        }

        byte[] buffer = new byte[(int)messageLength];

        await stream.ReadExactlyAsync(buffer);

        return Encoding.UTF8.GetString(buffer);
    }
}