using System.Net;
using System.Net.Sockets;

namespace PSI_IP_Scanner.Services
{
    public static class WakeOnLan
    {
        public static bool SendWakePacket(string macAddress)
        {
            try
            {
                macAddress = macAddress.Replace("-", "").Replace(":", "").Replace(".", "").Replace(" ", "");

                if (macAddress.Length != 12)
                    return false;

                var macBytes = new byte[6];
                for (int i = 0; i < 6; i++)
                {
                    macBytes[i] = Convert.ToByte(macAddress.Substring(i * 2, 2), 16);
                }

                var magicPacket = new byte[6 + (6 * 16)];
                for (int i = 0; i < 6; i++)
                    magicPacket[i] = 0xFF;

                for (int i = 0; i < 16; i++)
                {
                    Array.Copy(macBytes, 0, magicPacket, 6 + (i * 6), 6);
                }

                using var client = new UdpClient();
                client.EnableBroadcast = true;
                client.Send(magicPacket, magicPacket.Length, new IPEndPoint(IPAddress.Broadcast, 9));
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
