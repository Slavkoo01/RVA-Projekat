using System;
using System.Collections.Generic;
using System.ServiceModel;
using Common.Dtos;

namespace Common.Contracts
{
    [ServiceContract]
    public interface IObservatoryService
    {
        [OperationContract]
        List<ObservatoryDto> GetAll();
        [OperationContract] List<TelescopeDto> GetAllTelescopes();
        [OperationContract] List<LocationDto> GetAllLocations();

        [OperationContract]
        List<ObservatoryDto> Search(string query);

        [OperationContract]
        ObservatoryDto Add(ObservatoryDto dto);

        [OperationContract]
        ObservatoryDto Update(ObservatoryDto dto);

        [OperationContract]
        bool Delete(Guid id);

        [OperationContract]
        ObservatoryDto AdvanceState(Guid id);

        [OperationContract]
        void AddSatelliteObservation(SatelliteObservationDto observation, SatelliteDto satellite);
        [OperationContract]
        string Test();

        [OperationContract]
        TelescopeDto CreateTelescope(TelescopeDto dto);

        [OperationContract]
        LocationDto CreateLocation(LocationDto dto);
        [OperationContract]
        ObservatoryDto CreateObservatory(ObservatoryDto dto);
    }

}
