using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using TcpSocket.Shared.Encryption;
using TcpSocket.Shared.MessageStream;

string serverIp = "127.0.0.1";
int serverPort = 5000;

string? key = Environment.GetEnvironmentVariable(
    "TCP_ENCRYPTION_KEY");

if (string.IsNullOrWhiteSpace(key))
{
    Console.WriteLine("Encryption key is not configured.");
    return;
}

IEncryptionService encryptionService;
try
{
    encryptionService = new EncryptionService(
        Convert.FromBase64String(key));
}
catch (Exception ex) when (ex is FormatException or ArgumentException)
{
    Console.WriteLine($"Invalid encryption key: {ex.Message}");
    return;
}

using TcpClient tcpClient = new TcpClient();

try
{
    Console.WriteLine($"Connecting to server at {serverIp}:{serverPort}");
    await tcpClient.ConnectAsync(serverIp, serverPort);
    Console.WriteLine("Connected to server.");

    using NetworkStream networkStream = tcpClient.GetStream();
    SecureMessageStream secureStream = new SecureMessageStream(networkStream, encryptionService);

    Console.Write("Enter a request: ");
    string request = Console.ReadLine() ?? string.Empty;

    await secureStream.SendAsync(request);
    Console.WriteLine($"Sent request: {request}");

    Console.WriteLine($"Received response: ");

    string? response;
    bool receivedResponse = false;

    while ((response = await secureStream.ReceiveAsync()) is not null)
    {
        receivedResponse = true;
        Console.WriteLine(response);
    }

    Console.WriteLine();

    if (!receivedResponse)
    {
        Console.WriteLine("No response received.");
    }
    else
    {
        Console.WriteLine("Server closed the connection.");
    }
}
catch (CryptographicException)
{
    Console.WriteLine("Message authentication failed.");
}
catch(InvalidDataException ex)
{
    Console.WriteLine($"Invalid Message: {ex.Message}");
}
catch (SocketException ex)
{
    Console.WriteLine($"Connection error: {ex.Message}");
}
catch(IOException ex)
{
    Console.WriteLine($"Communication error: {ex.Message}");
}
finally
{
    tcpClient.Close();
    Console.WriteLine("Disconnected from server.");
}