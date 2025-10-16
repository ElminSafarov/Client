using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class ChatClient
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- MENYU ---");
            Console.WriteLine("1. Qeydiyyat (Sign Up)");
            Console.WriteLine("2. Daxil ol (Sign In)");
            Console.WriteLine("3. Cixis");
            Console.Write("Secim: ");
            string choice = Console.ReadLine();

            if (choice == "3")
            {
                Console.WriteLine("Proqram bitdi.");
                break;
            }

            try
            {
                using (TcpClient client = new TcpClient("127.0.0.1", 5000))
                {
                    NetworkStream stream = client.GetStream();

                    Console.Write("Istifadeci adi: ");
                    string username = Console.ReadLine();

                    Console.Write("Sifre: ");
                    string password = Console.ReadLine();

                    string command = choice == "1"
                        ? $"SIGNUP|{username}|{password}"
                        : $"SIGNIN|{username}|{password}";

                    Send(stream, command);
                    string response = Receive(stream);
                    Console.WriteLine("Server: " + response);

                    if (response == "Daxil olma ugurludur")
                    {


                        Console.WriteLine("Artig mesaj yaza bilersen! (exit yazaraq menyuya qayit)");
                        while (true)
                        {
                            string msg = Console.ReadLine();
                            if (msg.ToLower() == "exit") break;

                            Send(stream, $"MSG|{msg}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Xeta: " + ex.Message);
            }
        }
    }

    static void Send(NetworkStream stream, string message)
    {
        byte[] data = Encoding.UTF8.GetBytes(message);
        stream.Write(data, 0, data.Length);
    }

    static string Receive(NetworkStream stream)
    {
        byte[] buffer = new byte[1024];
        int bytes = stream.Read(buffer, 0, buffer.Length);
        return Encoding.UTF8.GetString(buffer, 0, bytes);
    }
}
