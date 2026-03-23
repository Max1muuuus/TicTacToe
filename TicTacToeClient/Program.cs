using System;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Client
{
    static async Task Main(string[] args)
    {
        await TCPClient();
    }

    static async Task TCPClient()
    {
        TcpClient client = new TcpClient();

        try
        {
            await client.ConnectAsync("127.0.0.1", 5000);
            Console.WriteLine("Підключено до сервера");
        }
        catch
        {
            Console.WriteLine("Не вдалося підключитися до сервера");
            return;
        }

        NetworkStream stream = client.GetStream();
        bool gameOver = false;

        while (!gameOver)
        {
            string message = await ReadMessage(stream);

            if (message == null)
            {
                Console.WriteLine("Сервер відключився");
                break;
            }

            if (message.StartsWith("START|"))
            {
                Console.WriteLine(message.Split('|')[1]);
            }
            else if (message.StartsWith("BOARD|"))
            {
                string board = message.Split('|')[1];
                PrintBoard(board);
            }
            else if (message == "YOUR_TURN")
            {
                Console.Write("Ваш хід (1-9): ");
                string input = Console.ReadLine();
                await SendMessage(stream, "MOVE|" + input);
            }
            else if (message.StartsWith("MESSAGE|"))
            {
                Console.WriteLine(message.Split('|')[1]);
            }
            else if (message.StartsWith("RESULT|"))
            {
                Console.WriteLine("Результат: " + message.Split('|')[1]);
                gameOver = true;
            }
        }

        stream.Close();
        client.Close();
        Console.WriteLine("Клієнт відключений");
    }

    static async Task SendMessage(NetworkStream stream, string message)
    {
        byte[] data = Encoding.UTF8.GetBytes(message + "\n");
        await stream.WriteAsync(data, 0, data.Length);
    }

    static async Task<string> ReadMessage(NetworkStream stream)
    {
        StringBuilder sb = new StringBuilder();
        byte[] buffer = new byte[1];

        while (true)
        {
            int bytesRead = await stream.ReadAsync(buffer, 0, 1);

            if (bytesRead == 0) return null;

            char ch = (char)buffer[0];

            if (ch == '\n') break;

            sb.Append(ch);
        }

        return sb.ToString().Trim();
    }

    static void PrintBoard(string board)
    {
        Console.WriteLine();
        Console.WriteLine(board[0] + " | " + board[1] + " | " + board[2]);
        Console.WriteLine("--+---+--");
        Console.WriteLine(board[3] + " | " + board[4] + " | " + board[5]);
        Console.WriteLine("--+---+--");
        Console.WriteLine(board[6] + " | " + board[7] + " | " + board[8]);
        Console.WriteLine();
    }
}