using Common.Dtos;
using ConsoleServer.DataStore;
using ConsoleServer.Repository;
using ConsoleServer.Services;
using ConsoleServer.DataStore;
using ConsoleServer.Repository;
using System;
using System.ServiceModel;
using ConsoleServer.DataStore.DataStoreStrategyPicker;

namespace ServerHost
{
    public class ServerHostManager : IDisposable
    {
        private ServiceHost _host;
        private IRepository<ObservatoryDto> _repo;
        private IStrategyPicker<ObservatoryDto> _picker = new StrategyPicker();
        public void Start()
        {
            Console.WriteLine("=== Observatory Server ===");

            var strategy = _picker.Choose();
            _repo = new ObservatoryRepository(strategy);


            _host = new ServiceHost(typeof(ObservatoryService));
            _host.Open();

            Console.WriteLine("Service running at:");
            foreach (var endpoint in _host.Description.Endpoints)
            {
                Console.WriteLine($" → {endpoint.Address}");
            }
            Console.WriteLine();
        }

        

        public void Stop()
        {
            if (_host != null)
            {
                _host.Close();
                _host = null;
            }
            Console.WriteLine("Service stopped.");
        }

        public void Dispose()
        {
            Stop();
        }
    }
}
