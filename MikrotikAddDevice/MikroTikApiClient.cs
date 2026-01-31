using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace MikrotikAddDevice
{
    public class MikroTikApiClient
    {
        private TcpClient client;
        private NetworkStream stream;

        public void Connect(string host, int port)
        {
            client = new TcpClient(host, port);
            stream = client.GetStream();
        }

        public void Login(string user, string pass)
        {
            SendSentence("/login", $"=name={user}", $"=password={pass}");
            ReadResponse();
        }

        public void AddFirewallRule(string mac)
        {
            SendSentence(
                "/ip/firewall/filter/add",
                "=chain=forward",
                "=in-interface=bridge1",
                $"=src-mac-address={mac}",
                "=action=accept",
                "=comment=ALLOW - PC TESTING"
            );

            var resp = ReadResponse();
            if (!resp.Contains("!done"))
                throw new Exception("API error: " + resp);
        }

        private void SendSentence(params string[] words)
        {
            foreach (var w in words)
                WriteWord(w);
            WriteWord(""); // end of sentence
        }

        private string ReadResponse()
        {
            StringBuilder sb = new StringBuilder();
            while (true)
            {
                string word = ReadWord();
                sb.AppendLine(word);
                if (word == "!done" || word == "!trap")
                    break;
            }
            return sb.ToString();
        }

        private void WriteWord(string word)
        {
            byte[] data = Encoding.ASCII.GetBytes(word);
            WriteLength(data.Length);
            stream.Write(data, 0, data.Length);
        }

        private string ReadWord()
        {
            int len = ReadLength();
            if (len == 0) return "";
            byte[] data = new byte[len];
            stream.Read(data, 0, len);
            return Encoding.ASCII.GetString(data);
        }

        private void WriteLength(int len)
        {
            stream.WriteByte((byte)len);
        }

        private int ReadLength()
        {
            return stream.ReadByte();
        }
    }
}
