using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

class Server
{
    static async Task Main(string[] args)
    {
        await TCPServer();
    }

    static async Task TCPServer()
    {
        TcpListener server = new TcpListener(IPAddress.Parse("127.0.0.1"), 5000);
        server.Start();
        Console.WriteLine("Сервер запущено. Очікування клієнта...");

        TcpClient client = await server.AcceptTcpClientAsync();
        Console.WriteLine("Клієнт підключився");

        NetworkStream stream = client.GetStream();

        char[] board = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };
        bool gameOver = false;

        await SendMessage(stream, "START|Гра почалась. Ви граєте X, сервер грає O");
        await SendMessage(stream, "BOARD|" + new string(board));

        while (!gameOver)
        {
            await SendMessage(stream, "YOUR_TURN");

            string move = await ReadMessage(stream);
            if (move == null)
            {
                Console.WriteLine("Клієнт відключився");
                break;
            }

            if (!move.StartsWith("MOVE|"))
            {
                await SendMessage(stream, "MESSAGE|Невірна команда");
                continue;
            }

            string[] parts = move.Split('|');
            int pos = int.Parse(parts[1]);

            if (parts.Length < 2 || pos < 1 || pos > 9)
            {
                await SendMessage(stream, "MESSAGE|Введіть число від 1 до 9");
                continue;
            }

            if (board[pos - 1] == 'X' || board[pos - 1] == 'O')
            {
                await SendMessage(stream, "MESSAGE|Ця клітинка вже зайнята");
                continue;
            }

            board[pos - 1] = 'X';
            await SendMessage(stream, "BOARD|" + new string(board));

            if (CheckWin(board, 'X'))
            {
                await SendMessage(stream, "RESULT|Ви перемогли");
                gameOver = true;
                break;
            }

            if (CheckDraw(board))
            {
                await SendMessage(stream, "RESULT|Нічия");
                gameOver = true;
                break;
            }

            int serverMove = GetServerMove(board);
            board[serverMove] = 'O';

            await SendMessage(stream, "MESSAGE|Сервер сходив у клітинку " + (serverMove + 1));
            await SendMessage(stream, "BOARD|" + new string(board));

            if (CheckWin(board, 'O'))
            {
                await SendMessage(stream, "RESULT|Сервер переміг");
                gameOver = true;
                break;
            }

            if (CheckDraw(board))
            {
                await SendMessage(stream, "RESULT|Нічия");
                gameOver = true;
                break;
            }
        }

        stream.Close();
        client.Close();
        server.Stop();

        Console.WriteLine("Гру завершено");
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

    static bool CheckWin(char[] b, char s)
    {
        return
            (b[0] == s && b[1] == s && b[2] == s) ||
            (b[3] == s && b[4] == s && b[5] == s) ||
            (b[6] == s && b[7] == s && b[8] == s) ||
            (b[0] == s && b[3] == s && b[6] == s) ||
            (b[1] == s && b[4] == s && b[7] == s) ||
            (b[2] == s && b[5] == s && b[8] == s) ||
            (b[0] == s && b[4] == s && b[8] == s) ||
            (b[2] == s && b[4] == s && b[6] == s);
    }

    static bool CheckDraw(char[] b)
    {
        for (int i = 0; i < b.Length; i++)
        {
            if (b[i] != 'X' && b[i] != 'O') return false;
        }
        return true;
    }

    static int GetServerMove(char[] board)
    {
        for (int i = 0; i < board.Length; i++)
        {
            if (board[i] != 'X' && board[i] != 'O') return i;
        }
        return -1;
    }
}