//using System;
//using System.Net;
//using System.Net.Sockets;
//using System.Text;
//using System.Threading.Tasks;
//using System.Collections.Generic;

//class Server
//{
//    static TcpListener listener;
//    static List<TcpClient> clients = new List<TcpClient>();

//    static async Task Main()
//    {
//        listener = new TcpListener(IPAddress.Any, 5000);
//        listener.Start();
//        Console.WriteLine("Сервер запущено...");

//        while (true)
//        {
//            TcpClient client = await listener.AcceptTcpClientAsync();
//            clients.Add(client);
//            Console.WriteLine("Новий клієнт підключився.");
//            _ = HandleClient(client);
//        }
//    }

//    static async Task HandleClient(TcpClient client)
//    {
//        var stream = client.GetStream();
//        byte[] buffer = new byte[1024];

//        try
//        {
//            while (true)
//            {
//                int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
//                if (bytes == 0) break;

//                string message = Encoding.UTF8.GetString(buffer, 0, bytes);
//                Console.WriteLine($"Отримано: {message}");
//                await BroadcastMessage(message, client);
//            }
//        }
//        finally
//        {
//            clients.Remove(client);
//            client.Close();
//        }
//    }

//    static async Task BroadcastMessage(string message, TcpClient sender)
//    {
//        byte[] data = Encoding.UTF8.GetBytes(message);
//        foreach (var client in clients)
//        {
//            if (client == sender) continue;
//            await client.GetStream().WriteAsync(data, 0, data.Length);
//        }
//    }
//}
using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Client
{
    static async Task Main()
    {
        Console.Write("Введіть ім'я користувача: ");
        string username = Console.ReadLine();

        Console.WriteLine("Оберіть колір (наприклад: Red, Green, Yellow, Cyan): ");
        ConsoleColor color = Enum.Parse<ConsoleColor>(Console.ReadLine(), true);

        TcpClient client = new TcpClient();
        await client.ConnectAsync("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();

        _ = ReceiveMessages(stream);

        while (true)
        {
            string message = Console.ReadLine();
            if (message.ToLower() == "exit") break;

            string fullMessage = $"{username}|{color}|{message}";
            byte[] data = Encoding.UTF8.GetBytes(fullMessage);
            await stream.WriteAsync(data, 0, data.Length);
        }

        client.Close();
    }

    static async Task ReceiveMessages(NetworkStream stream)
    {
        byte[] buffer = new byte[1024];
        while (true)
        {
            int bytes = await stream.ReadAsync(buffer, 0, buffer.Length);
            if (bytes == 0) break;

            string fullMessage = Encoding.UTF8.GetString(buffer, 0, bytes);
            string[] parts = fullMessage.Split('|');
            if (parts.Length < 3) continue;

            string user = parts[0];
            ConsoleColor color = Enum.Parse<ConsoleColor>(parts[1]);
            string text = parts[2];

            Console.ForegroundColor = color;
            Console.WriteLine($"[{user}]: {text}");
            Console.ResetColor();
        }
    }
}
