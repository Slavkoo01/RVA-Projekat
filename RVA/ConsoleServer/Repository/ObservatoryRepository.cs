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
        private readonly List<ObservatoryDto> _data;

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
            _data.Add(new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Belgrade Observatory",
                ObservedObject = "Mars",
                ObservationDate = DateTime.Now,
                UtilizedTelescope = new TelescopeDto
                {
                    Type = TelescopeType.REFRACTING,
                    Label = "Main Scope",
                    Precision = 0.95
                },
                ObservatoryLocation = new LocationDto
                {
                    Latitude = 44.8176,
                    Longitude = 20.4569
                },
                State = ObservatoryState.ACTIVE
            });

            _data.Add(new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Novi Sad Observatory",
                ObservedObject = "Jupiter",
                ObservationDate = DateTime.Now.AddDays(-2),
                UtilizedTelescope = new TelescopeDto
                {
                    Type = TelescopeType.REFLECTING,
                    Label = "Backup Scope",
                    Precision = 0.88
                },
                ObservatoryLocation = new LocationDto
                {
                    Latitude = 45.2671,
                    Longitude = 19.8335
                },
                State = ObservatoryState.EQIPMENT_CALIBRATION
            });

            _data.Add(new ObservatoryDto
            {
                Id = Guid.NewGuid(),
                Name = "Niš Observatory",
                ObservedObject = "Saturn",
                ObservationDate = DateTime.Now.AddDays(-7),
                UtilizedTelescope = new TelescopeDto
                {
                    Type = TelescopeType.CATADIOPTRIC,
                    Label = "Mobile Scope",
                    Precision = 0.90
                },
                ObservatoryLocation = new LocationDto
                {
                    Latitude = 43.3209,
                    Longitude = 21.8958
                },
                State = ObservatoryState.INACTIVE
            });
        }
    }
}
