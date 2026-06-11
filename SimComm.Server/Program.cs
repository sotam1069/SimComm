using SimComm.Shared;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;

Console.WriteLine("SimComm Server starting...");

var clients = new List<TcpClient>();
var listener = new TcpListener(IPAddress.Any, 5000);
listener.Start();

Console.WriteLine("Server listening on port 5000.");

while (true)
{
    TcpClient client = await listener.AcceptTcpClientAsync();
    clients.Add(client);
    _ = HandleClientAsync(client, clients);
}

async Task HandleClientAsync(TcpClient client,  List<TcpClient> allClients)
{
    NetworkStream stream = client.GetStream();
    byte[] buffer = new byte[4096];

    try
    {
        while (true)
        {
            int bytesRead = await stream.ReadAsync(buffer);
            if (bytesRead == 0) break;

            string json = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            Packet? packet = JsonSerializer.Deserialize<Packet>(json);

            if(packet != null)
            {
                Console.WriteLine($"[{packet.Type}] Entity: {packet.Entity?.Name} " +
                                $"Position: ({packet.Entity?.X}, {packet.Entity?.Y}, {packet.Entity?.Z}) " +
                                $"Speed: {packet.Entity?.Speed} Direction: {packet.Entity?.Direction}");

                await BroadcastAsync(json, client, allClients);
            }
        }
    }

    catch(Exception ex)
    {
        Console.WriteLine($"Client disconnected: {ex.Message}");
    }
    finally
    {
        allClients.Remove(client);
        client.Close();
    }
}

async Task BroadcastAsync(string json, TcpClient sender, List<TcpClient> allClients)
{
    byte[] data = Encoding.UTF8.GetBytes(json);
    foreach(var client in allClients.ToList())
    {
        if (client == sender) continue;
        try
        {
            await client.GetStream().WriteAsync(data);
        }
        catch
        {
            allClients.Remove(client);
        }
    }
}