using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class SimpleSocketServer
{
    static void Main()
    {
        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, 5000);
        
        socket.Bind(endPoint);
        socket.Listen(10);
        var handler =  socket.Accept();

        byte[] buffer = new byte[1024];

        StringBuilder builder = new StringBuilder();
        
        // Цей трохи дивний цикл був зроблений мною щоб програму можна було
        // запускати з терміналу, він читає символ за символом до |n
        while (true)
        {
            int bytes = handler.Receive(buffer);
            string inputMessage = Encoding.UTF8.GetString(buffer, 0, bytes);
            builder.Append(inputMessage);

            if (inputMessage.Contains('\n'))
            {
                break;
            }
        }
        string message = builder.ToString();

        Console.WriteLine("The whole message arrived!");
        Console.WriteLine($"Received message: {message}");

        string outputMessage = $"Echo: {message}";
        
        handler.Send(Encoding.UTF8.GetBytes(outputMessage));

        socket.Close();
        handler.Close();
    }
}