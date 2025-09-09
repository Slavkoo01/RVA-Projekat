using Common.Dtos;
using ConsoleServer.DataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleServer.Repository
{
    public class LocationRepository : IRepository<LocationDto>
    {
        private readonly IDataStoreStrategy<LocationDto> _strategy;
        private readonly List<LocationDto> _data = Lists.locationDtos;
        public LocationRepository(IDataStoreStrategy<LocationDto> strategy)
        {
            _strategy = strategy;
            _data = _strategy.Load();

            if (_data.Count == 0)
            {
                SeedData();
                Save();
            }
        }
        public void Add(LocationDto entity)
        {
            _data.Add(entity);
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

        public List<LocationDto> GetAll() => _data;

        public LocationDto GetById(Guid id) => _data.FirstOrDefault(o => o.LocationId == id);

        public void Save() => _strategy.Save(_data);

        public void Update(LocationDto entity)
        {
            var index = _data.FindIndex(o => o.LocationId == entity.LocationId);
            if (index >= 0)
                _data[index] = entity;
            Save();
        }
        private void SeedData()
        {
            var allObservatoryIds = Lists.observatoryDtos.Select(o => o.Id).ToList();

            Lists.locationDtos.Clear();
            _data.Add(new LocationDto
            {
                LocationId = Guid.NewGuid(),
                Latitude = 44.7866,   // Beograd
                Longitude = 20.4489,
                Observatories = new List<Guid>()
            });
            _data.Add(new LocationDto
            {
                LocationId = Guid.NewGuid(),
                Latitude = 45.2517,   // Novi Sad
                Longitude = 19.8369,
                Observatories = new List<Guid>()
            });
            _data.Add(new LocationDto
            {
                LocationId = Guid.NewGuid(),
                Latitude = 43.3209,   // Niš
                Longitude = 21.8958,
                Observatories = new List<Guid>()
            });

            Lists.locationDtos = _data;
        }
    }
}
