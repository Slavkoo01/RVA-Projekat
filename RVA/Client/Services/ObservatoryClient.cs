using System.ServiceModel;
using System.ServiceModel.Channels;
using Common.Contracts;
using Common.Dtos;
using Common.Logging;

namespace Client.Services
{
    public class ObservatoryClient : IDisposable
    {
        private readonly ChannelFactory<IObservatoryService> _factory;
        private readonly IObservatoryService _proxy;

        public ObservatoryClient()
        {
            try
            {
                Binding binding = new NetTcpBinding();

                var address = new EndpointAddress("net.tcp://localhost:9001/ObservatoryService");

                _factory = new ChannelFactory<IObservatoryService>(binding, address);
                _proxy = _factory.CreateChannel();

                Logger.ClientInfo("Client connected to ObservatoryService at net.tcp://localhost:9001/ObservatoryService");
            }
            catch (Exception ex)
            {
                Logger.ClientError($"Failed to connect to server: {ex.Message}");
                throw;
            }
        }
        public string Test()
        {
            return _proxy.Test();
        }
        public List<ObservatoryDto> GetAll()
        {
            try
            {
                var result = _proxy.GetAll();
                Logger.ClientInfo($"GetAll called. Received {result.Count} observatories.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"GetAll failed: {ex.Message}");
                throw;
            }
        }

        public List<TelescopeDto> GetAllTelescopes()
        {
            try
            {
                var result = _proxy.GetAllTelescopes();
                Logger.ClientInfo($"GetAllTelescopes called. Received {result.Count} telescopes.");
                return result;
            }
            catch (Exception ex) { Logger.ClientError($"GetAllTelescopes failed: {ex.Message}"); throw; }
        }

        public List<LocationDto> GetAllLocations()
        {
            try
            {
                var result = _proxy.GetAllLocations();
                Logger.ClientInfo($"GetAllLocations called. Received {result.Count} locations.");
                return result;
            }
            catch (Exception ex) { Logger.ClientError($"GetAllLocations failed: {ex.Message}"); throw; }
        }


        public List<ObservatoryDto> Search(string query)
        {
            try
            {
                var result = _proxy.Search(query);
                Logger.ClientInfo($"Search called with '{query}'. Found {result.Count} observatories.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"Search failed: {ex.Message}");
                throw;
            }
        }

        public ObservatoryDto Add(ObservatoryDto dto)
        {
            try
            {
                var result = _proxy.Add(dto);
                Logger.ClientInfo($"Add called. Added observatory with ID {result.Id}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"Add failed: {ex.Message}");
                throw;
            }
        }

        public ObservatoryDto Update(ObservatoryDto dto)
        {
            try
            {
                var result = _proxy.Update(dto);
                Logger.ClientInfo($"Update called. Updated observatory with ID {dto.Id}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"Update failed: {ex.Message}");
                throw;
            }
        }

        public bool Delete(Guid id)
        {
            try
            {
                var result = _proxy.Delete(id);
                Logger.ClientInfo($"Delete called. Deleted observatory with ID {id}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"Delete failed: {ex.Message}");
                throw;
            }
        }

        public ObservatoryDto AdvanceState(Guid id)
        {
            try
            {
                var result = _proxy.AdvanceState(id);
                Logger.ClientInfo($"AdvanceState called for ID {id}. New state: {result?.State}");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"AdvanceState failed: {ex.Message}");
                throw;
            }
        }

        public List<SatelliteDto> GetAllSatellites()
        {
            try
            {
                var result = _proxy.GetAllSatellites();
                Logger.ClientInfo($"GetAllSatellites called. Received {result?.Count ?? 0} satellites.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"GetAllSatellites failed: {ex.Message}");
                throw;
            }
        }

        public SatelliteDto GetSatelliteById(Guid id)
        {
            try
            {
                var result = _proxy.GetSatelliteById(id);
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"GetSatelliteById failed: {ex.Message}");
                throw;
            }
        }

        public SatelliteDto CreateSatellite(SatelliteDto dto)
        {
            try
            {
                var result = _proxy.CreateSatellite(dto);
                Logger.ClientInfo($"CreateSatellite called. Created satellite with ID {result.SatelliteId}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"CreateSatellite failed: {ex.Message}");
                throw;
            }
        }

        public SatelliteDto UpdateSatellite(SatelliteDto dto)
        {
            try
            {
                var result = _proxy.UpdateSatellite(dto);
                Logger.ClientInfo($"UpdateSatellite called. Updated satellite with ID {dto.SatelliteId}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"UpdateSatellite failed: {ex.Message}");
                throw;
            }
        }

        public bool DeleteSatellite(Guid id)
        {
            try
            {
                var result = _proxy.DeleteSatellite(id);
                Logger.ClientInfo($"DeleteSatellite called. Deleted satellite with ID {id}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"DeleteSatellite failed: {ex.Message}");
                throw;
            }
        }

        public void AddSatelliteObservation(SatelliteObservationDto obs, SatelliteDto sat)
        {
            try
            {
                _proxy.AddSatelliteObservation(obs, sat);
                Logger.ClientInfo($"AddSatelliteObservation called for Satellite.");
            }
            catch (Exception ex)
            {
                Logger.ClientError($"AddSatelliteObservation failed: {ex.Message}");
                throw;
            }
        }

        public void Dispose()
        {
            try
            {
                // close channel if open
                var channel = _proxy as IClientChannel;
                if (channel != null)
                {
                    if (channel.State == CommunicationState.Opened)
                        channel.Close();
                    else if (channel.State != CommunicationState.Closed)
                        channel.Abort();
                }

                if (_factory != null)
                {
                    if (_factory.State == CommunicationState.Opened)
                        _factory.Close();
                    else if (_factory.State != CommunicationState.Closed)
                        _factory.Abort();
                }
                Logger.ClientInfo("WCF client closed successfully.");
            }
            catch (Exception ex)
            {
                Logger.ClientWarn($"Disposing factory failed, aborting instead: {ex.Message}");
                try { _factory?.Abort(); } catch { }
            }
        }

        public TelescopeDto CreateTelescope(TelescopeDto dto)
        {
            try
            {
                var result = _proxy.CreateTelescope(dto);
                Logger.ClientInfo($"CreateTelescope called. Created telescope with ID {result.TelescopeId}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"CreateTelescope failed: {ex.Message}");
                throw;
            }
        }

        public LocationDto CreateLocation(LocationDto dto)
        {
            try
            {
                var result = _proxy.CreateLocation(dto);
                Logger.ClientInfo($"CreateLocation called. Created location with ID {result.LocationId}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"CreateLocation failed: {ex.Message}");
                throw;
            }
        }

        public ObservatoryDto CreateObservatory(ObservatoryDto dto)
        {
            try
            {
                var result = _proxy.CreateObservatory(dto);
                Logger.ClientInfo($"CreateObservatory called. Created observatory with ID {result.Id}.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ClientError($"CreateLocation failed: {ex.Message}");
                throw;
            }
        }

    }
}
