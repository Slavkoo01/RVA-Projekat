using Common.Logging;
using ServerHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleServer
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Logger.Info("=== Server starting up with explicit config ===");
            using (var manager = new ServerHostManager())
            {
                manager.Start();

                Console.WriteLine("Press ENTER to stop service...");
                Console.ReadLine();

                manager.Stop();
            }
        }
    }
}
