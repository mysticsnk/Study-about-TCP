using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class SimpleSocketClient
{
    static void Main()
    {
        Socket socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        IPEndPoint endPoint = new IPEndPoint(IPAddress.Loopback, 5000);
        socket.Connect(endPoint);

        string sentMessage = "Hello frogs\n";
        byte[] sentBytes = Encoding.UTF8.GetBytes(sentMessage);
        socket.Send(sentBytes);

        byte[] buffer = new byte[1024];
        int receivedBytes = socket.Receive(buffer);

        string receivedMessage = Encoding.UTF8.GetString(buffer, 0, receivedBytes);

        Console.WriteLine(receivedMessage);
        socket.Close();
    }
}