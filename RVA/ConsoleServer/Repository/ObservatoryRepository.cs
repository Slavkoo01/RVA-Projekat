using Common.Dtos;
using Common.Enums;
using ConsoleServer.DataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleServer.Repository
{
    public class ObservatoryRepository : IRepository<ObservatoryDto>
    {
        private readonly IDataStoreStrategy<ObservatoryDto> _strategy;
        private readonly List<ObservatoryDto> _data = Lists.observatoryDtos;


        public ObservatoryRepository(IDataStoreStrategy<ObservatoryDto> strategy)
        {
            _strategy = strategy;
            _data = _strategy.Load();

            if (_data.Count == 0)
            {
                SeedData();
                Save();
            }
        }

        public List<ObservatoryDto> GetAll() => _data;

        public ObservatoryDto GetById(Guid id) => _data.FirstOrDefault(o => o.Id == id);

        public void Add(ObservatoryDto entity)
        {
            _data.Add(entity);
            Save();
        }

        public void Update(ObservatoryDto entity)
        {
            var index = _data.FindIndex(o => o.Id == entity.Id);
            if (index >= 0)
                _data[index] = entity;
            Save();
        }

        public void Delete(Guid id)
        {
            var entity = GetById(id);
            if (entity != null)
            {
                _data.Remove(entity);
                Save();
            }
        }

        public void Save() => _strategy.Save(_data);

        private void SeedData()
        {
            // Ensure locations exist (we keep Lists.locationDtos as authoritative for locations)
            if (Lists.locationDtos.Count < 3)
            {
                Lists.locationDtos.Clear();
                Lists.locationDtos.Add(new LocationDto
                {
                    LocationId = Guid.NewGuid(),
                    Latitude = 44.7866,   // Beograd
                    Longitude = 20.4489,
                    Observatories = new List<Guid>()
                });
                Lists.locationDtos.Add(new LocationDto
                {
                    LocationId = Guid.NewGuid(),
                    Latitude = 45.2517,   // Novi Sad
                    Longitude = 19.8369,
                    Observatories = new List<Guid>()
                });
                Lists.locationDtos.Add(new LocationDto
                {
                    LocationId = Guid.NewGuid(),
                    Latitude = 43.3209,   // Niš
                    Longitude = 21.8958,
                    Observatories = new List<Guid>()
                });
            }

            // Ensure telescopes exist (we keep Lists.telescopeDtos as authoritative for telescopes)
            if (Lists.telescopeDtos.Count < 3)
            {
                Lists.telescopeDtos.Clear();
                Lists.telescopeDtos.Add(new TelescopeDto
                {
                    TelescopeId = Guid.NewGuid(),
                    Type = TelescopeType.REFRACTING,
                    Label = "Main Scope",
                    Precision = 10.0,
                    Observatories = new List<Guid>()
                });
                Lists.telescopeDtos.Add(new TelescopeDto
                {
                    TelescopeId = Guid.NewGuid(),
                    Type = TelescopeType.REFLECTING,
                    Label = "Side Reflector",
                    Precision = 7.5,
                    Observatories = new List<Guid>()
                });
                Lists.telescopeDtos.Add(new TelescopeDto
                {
                    TelescopeId = Guid.NewGuid(),
                    Type = TelescopeType.CATADIOPTRIC,
                    Label = "Wide Field",
                    Precision = 5.0,
                    Observatories = new List<Guid>()
                });
            }

            // Clear the repository's working list (not the static Lists directly)
            _data.Clear();

            // Create observatories and add them to the repository's _data
            var obs1 = new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Belgrade Observatory",
                ObservedObject = "Mars",
                ObservationDate = DateTime.Now,
                TelescopeId = Lists.telescopeDtos[0].TelescopeId,
                LocationId = Lists.locationDtos[0].LocationId,
                State = ObservatoryState.ACTIVE
            };

            var obs2 = new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Novi Sad Observatory",
                ObservedObject = "Jupiter",
                ObservationDate = DateTime.Now.AddDays(-2),
                TelescopeId = Lists.telescopeDtos[1].TelescopeId,
                LocationId = Lists.locationDtos[1].LocationId,
                State = ObservatoryState.EQIPMENT_CALIBRATION
            };

            var obs3 = new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Niš Observatory",
                ObservedObject = "Saturn",
                ObservationDate = DateTime.Now.AddDays(-7),
                TelescopeId = Lists.telescopeDtos[2].TelescopeId,
                LocationId = Lists.locationDtos[2].LocationId,
                State = ObservatoryState.INACTIVE
            };

            _data.Add(obs1);
            _data.Add(obs2);
            _data.Add(obs3);

            // Update reverse refs on telescopes and locations (they live in Lists.*)
            foreach (var o in _data)
            {
                var tel = Lists.telescopeDtos.FirstOrDefault(t => t.TelescopeId == o.TelescopeId);
                if (tel != null)
                {
                    if (tel.Observatories == null) tel.Observatories = new List<Guid>();
                    if (!tel.Observatories.Contains(o.Id)) tel.Observatories.Add(o.Id);
                }

                var loc = Lists.locationDtos.FirstOrDefault(l => l.LocationId == o.LocationId);
                if (loc != null)
                {
                    if (loc.Observatories == null) loc.Observatories = new List<Guid>();
                    if (!loc.Observatories.Contains(o.Id)) loc.Observatories.Add(o.Id);
                }
            }

            // Make sure the global Lists reference reflects the current repository data
            // (so other code that accesses Lists.observatoryDtos sees same content)
            Lists.observatoryDtos = _data;
        }
    }
}
