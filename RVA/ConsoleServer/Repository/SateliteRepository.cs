using Common.Dtos;
using ConsoleServer.DataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleServer.Repository
{
    public class SateliteRepository : IRepository<SatelliteDto>
    {
        private readonly IDataStoreStrategy<SatelliteDto> _strategy;
        private readonly List<SatelliteDto> _data = Lists.satelliteDtos;

        public SateliteRepository(IDataStoreStrategy<SatelliteDto> strategy)
        {
            _strategy = strategy;
            _data = _strategy.Load();

            if (_data.Count == 0)
            {
                SeedData();
                Save();
            }
        }

        private void SeedData()
        {
            Lists.satelliteDtos.Clear();
            _data.Add(new SatelliteDto
            {
                SatelliteId = Guid.NewGuid(),
                Designation = "Main Scope",
                Position = "44.7866, 20.4489",
                Altitude = 150.0,
            });

            Lists.satelliteDtos = _data;
        }

        public void Add(SatelliteDto entity)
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

        public List<SatelliteDto> GetAll() => _data;

        public SatelliteDto GetById(Guid id) => _data.FirstOrDefault(o => o.SatelliteId == id);

        public void Save() => _strategy.Save(_data);

        public void Update(SatelliteDto entity)
        {
            var index = _data.FindIndex(o => o.SatelliteId == entity.SatelliteId);
            if (index >= 0)
                _data[index] = entity;
            Save();
        }
    }
}
