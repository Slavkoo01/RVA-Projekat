using Common.Logging;
using ConsoleServer.Services;
using ServerHost;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;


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
