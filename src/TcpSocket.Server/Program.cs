using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using TcpSocket.Server.Services;
using TcpSocket.Shared.Encryption;
using TcpSocket.Shared.MessageStream;

IPAddress iPAddress = IPAddress.Loopback;
int port = 5000;
string? key = Environment.GetEnvironmentVariable("TCP_ENCRYPTION_KEY");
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
catch (Exception ex) when (
    ex is FormatException or ArgumentException)
{
    Console.WriteLine($"Invalid encryption key: {ex.Message}");
    return;
}

TcpListener tcpListener = new TcpListener(iPAddress, port);


RequestService requestService = new RequestService();

try
{
    tcpListener.Start();
    Console.WriteLine($"Server started on {iPAddress}:{port}");
    Console.WriteLine("Waiting for client connection...");

    while(true)
    {
        TcpClient tcpClient = await tcpListener.AcceptTcpClientAsync();
        _ = HandleClientAsync(tcpClient, requestService, encryptionService);
    }
}
catch (SocketException ex)
{
    Console.WriteLine($"Socket error: {ex.Message}");
}
catch (IOException ex)
{
    Console.WriteLine($"I/O error: {ex.Message}");
}
finally
{
    tcpListener.Stop();
    Console.WriteLine("Server stopped.");
}

static async Task HandleClientAsync(TcpClient tcpClient, RequestService requestService, IEncryptionService encryptionService)
{
    using (tcpClient)
    {
        string clientEndPoint = "Unknown";

        try
        {
            clientEndPoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Unknown";
            Console.WriteLine($"[{clientEndPoint}] Client connected.");

            using NetworkStream networkStream = tcpClient.GetStream();

            SecureMessageStream secureStream =
                new SecureMessageStream(
                    networkStream,
                    encryptionService);

            string? request = await secureStream.ReceiveAsync();

            if (request != null)
            {
                Console.WriteLine($"[{clientEndPoint}] Received request: {request}");
                int? count = requestService.GetResponseCount(request);

                if (count is null)
                {
                    await secureStream.SendAsync("EMPTY");
                    Console.WriteLine($"[{clientEndPoint}] Sent response: EMPTY");
                    return;

                }
                Console.WriteLine($"[{clientEndPoint}] Sent response: Count: {count.Value}");
                for (int i = 0; i < count.Value; i++)
                {
                    string time = DateTime.Now.ToString("dd-MM-yyyy HH:mm:ss");
                    await secureStream.SendAsync(time);
                    if (i < count.Value - 1)
                    {
                        await Task.Delay(1000);
                    }
                }
                Console.WriteLine($"[{clientEndPoint}] Req processing completed");
            }
            else
            {
                Console.WriteLine($"[{clientEndPoint}] Received null request.");
                return;
            }
        }
        catch (CryptographicException)
        {
            Console.WriteLine($"[{clientEndPoint}] Message authentication failed.");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"[{clientEndPoint}] Communication error: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[{clientEndPoint}] Unexpected error: {ex.Message}");
        }
        finally
        {
            tcpClient.Close();
            Console.WriteLine($"[{clientEndPoint}] Client disconnected.");
        }
    }
}