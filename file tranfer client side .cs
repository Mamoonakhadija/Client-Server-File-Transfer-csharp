using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
class FileClient
{
    static void Main()
    {
        var c = new TcpClient("10.10.20.81", 5000);
        var ns = c.GetStream();
        Console.Write("enter file name:");
        string name = Console.ReadLine();
        ns.Write(Encoding.UTF8.GetBytes(name));
        byte[] buf = new byte[8769];
        using var fs = new FileStream("received_" + name, FileMode.Create);
        int bytes;
        while ((bytes = ns.Read(buf)) > 0) fs.Write(buf, 0, bytes);
        Console.WriteLine($"file saved as Received_{name}");
        ns.Close();
        c.Close();

            
    }
}