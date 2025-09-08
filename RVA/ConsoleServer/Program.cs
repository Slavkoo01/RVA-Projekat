using ServerHost;
using System;

namespace ConsoleServer
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using (ServerHostManager manager = new ServerHostManager()) 
            {
                manager.Start();
                Console.WriteLine("Press any button to close...");
                Console.ReadLine();
                manager.Stop();

            }
        }
    }
}
