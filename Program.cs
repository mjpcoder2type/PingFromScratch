// Ping Tool (more or less) from scratch in C#
// Author : Marlon J Peters
// email : turtlesdontcry@aol.com
// Thursday, December 17th, 2026 Approximately 8AM BEGIN
// Thursday, December 17th, 2026 Approximately 9AM END
// Operating System : Linux Mint
/**********Below is IMPORTANT**********/
// on Linux this potentially requires additional permissions
// as it deals with raw socket access
// has to be ran with sudo EXAMPLE: sudo dotnet run
// not for production...there are easier and safer ways to do this
// educational and portfolio usage only
// var is used here...comparable to the auto keyword in c++...not the biggest fan of inferring types
// but C#'s var is strongly typed after the inference in contrast to other languages..plus one for C#

using System;
using System.Net;
using System.Net.Sockets;

namespace CSharpPingTool
{

class Program
{
    static void Main(string[] args)
    {
        string HostAddress="8.8.8.8"; // Google DNS....pretty much a go-to in such cases
        IPAddress InternetProtocol = Dns.GetHostAddresses(HostAddress)[0];
        using var MainSocket = new Socket(AddressFamily.InterNetwork, SocketType.Raw,ProtocolType.Icmp);
        MainSocket.ReceiveTimeout = 2500;

        byte[] MainPacket = PacketIcmpMethod();
        var EndPointMain = new IPEndPoint(InternetProtocol, 0);

        MainSocket.SendTo(MainPacket, EndPointMain);

        byte[] MainBuffer = new byte[1024];
        EndPoint RemoteEndPointMain = new IPEndPoint(IPAddress.Any,0);

        try
        {
            int MainBytesRead = MainSocket.ReceiveFrom(MainBuffer, ref RemoteEndPointMain);
            Console.WriteLine($"Received reply from {RemoteEndPointMain}: total bytes come to: {MainBytesRead}");

        }
        catch (SocketException)
        {
            Console.WriteLine("Provided Request has timed out...");
            Console.WriteLine("Recheck your code, Marlon!");

        }


    }

    static byte[] PacketIcmpMethod()
    {
        byte[] MethodPacket = new byte[8];
        MethodPacket[0] = 8;
        MethodPacket[1] = 0;
        // [2]-[3] calculated below in method...to avoid confusion when I look at this later!
        MethodPacket[4] = 0;
        MethodPacket[5] = 1;
        MethodPacket[6] = 0;
        MethodPacket[7] = 1;

        ushort CalculateCheckSum = ChecksumMethod(MethodPacket);
        MethodPacket[2] = (byte)(CalculateCheckSum >> 8);
        MethodPacket[3] = (byte)(CalculateCheckSum & 0xFF); // maximum value of an unsigned 8 bit byte...noting here for my own later self...


        return MethodPacket;
    }

    static ushort ChecksumMethod(byte[] MethodChecksumData)
    {
        uint SumForLoops = 0;
        for(int iter=0;iter<MethodChecksumData.Length;iter+=2)
        {
            ushort SizeWord = (ushort)((MethodChecksumData[iter] << 8) + (iter + 1 < MethodChecksumData.Length ? MethodChecksumData[iter + 1]:0));
            SumForLoops +=SizeWord;
        }
        while ((SumForLoops >> 16) != 0)
        {
            SumForLoops = (SumForLoops & 0xFFFF) + (SumForLoops >> 16); // maximum value of unsigned 16 bit integer...my notes for later
        }
        return (ushort)~SumForLoops;
    }
  }
}