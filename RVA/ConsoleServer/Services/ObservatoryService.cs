using Common.Contracts;
using Common.Dtos;
using Common.Enums;
using Common.Adapter;
using ConsoleServer.DataStore.DataStoreStrategyPicker;
using ConsoleServer.Repository;
using System;
using System.Collections.Generic;


namespace ConsoleServer.Services
{
    public class ObservatoryService : IObservatoryService
    {
        private readonly IRepository<ObservatoryDto> _repo;
        private IStrategyPicker<ObservatoryDto> _picker;
        public ObservatoryService()
        {
            _picker = new StrategyPicker();
            var strategy = _picker.Choose();
            _repo = new ObservatoryRepository(strategy);
        }

        public List<ObservatoryDto> GetAll() => _repo.GetAll();

        public List<ObservatoryDto> Search(string query)
        {
            query = query?.ToLower() ?? "";
            return _repo.GetAll().FindAll(o =>
                o.Name.ToLower().Contains(query) ||
                o.ObservedObject.ToLower().Contains(query) ||
                o.UtilizedTelescope.Label.ToLower().Contains(query));
        }

        public ObservatoryDto Add(ObservatoryDto dto)
        {
            dto.Id = Guid.NewGuid();
            _repo.Add(dto);
            _repo.Save();
            return dto;
        }

        public ObservatoryDto Update(ObservatoryDto dto)
        {
            _repo.Update(dto);
            _repo.Save();
            return dto;
        }

        public bool Delete(Guid id)
        {
            _repo.Delete(id);
            _repo.Save();
            return true;
        }
        public void AddSatelliteObservation(SatelliteObservationDto obs, SatelliteDto sat)
        {
            var adapter = new SatelliteAdapter(obs, sat);
            var observatoryDto = adapter.ToObservatoryDto();
            _repo.Add(observatoryDto);
        }


        public ObservatoryDto AdvanceState(Guid id)
        {
            var obs = _repo.GetById(id);
            if (obs == null) return null;

            switch (obs.State)
            {
                case ObservatoryState.ACTIVE:
                    obs.State = ObservatoryState.EQIPMENT_CALIBRATION;
                    break;

                case ObservatoryState.EQIPMENT_CALIBRATION:
                    obs.State = ObservatoryState.SPECIAL_MISSION;
                    break;

                case ObservatoryState.SPECIAL_MISSION:
                    obs.State = ObservatoryState.INACTIVE;
                    break;

                default:
                    obs.State = ObservatoryState.ACTIVE;
                    break;
            }


            _repo.Update(obs);
            _repo.Save();
            return obs;
        }
    }
}
