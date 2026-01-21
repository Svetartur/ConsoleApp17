using System.Text;

namespace ConsoleApp17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (FileStream fs = new FileStream("test.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite))
            {

                byte[] data = Encoding.UTF8.GetBytes("Hello, World!");

                fs.Write(data, 0, data.Length);

                fs.Position = 0;

                int buf;
                do
                {
                    buf = fs.ReadByte();

                    if (buf == -1) break;

                    Console.Write(Convert.ToChar(buf));
                } while (true);
                Console.WriteLine();

                fs.Position = 0;

                byte[] buffer = new byte[(int)fs.Length];
                fs.Read(buffer, 0, buffer.Length);
                Console.WriteLine(Encoding.UTF8.GetString(buffer));
            }
        }
    }
}
