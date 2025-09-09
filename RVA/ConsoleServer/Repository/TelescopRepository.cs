using Common.Dtos;
using Common.Enums;
using ConsoleServer.DataStore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleServer.Repository
{
    public class TelescopRepository : IRepository<TelescopeDto>
    {

        private readonly IDataStoreStrategy<TelescopeDto> _strategy;
        private readonly List<TelescopeDto> _data = Lists.telescopeDtos;

        public TelescopRepository(IDataStoreStrategy<TelescopeDto> strategy)
        {
            _strategy = strategy;
            _data = _strategy.Load();

            if (_data.Count == 0)
            {
                SeedData();
                Save();
            }

        }
        public void Add(TelescopeDto entity)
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

        public List<TelescopeDto> GetAll() => _data;

        public TelescopeDto GetById(Guid id) => _data.FirstOrDefault(o => o.TelescopeId == id);

        public void Save() => _strategy.Save(_data);

        public void Update(TelescopeDto entity)
        {
            var index = _data.FindIndex(o => o.TelescopeId == entity.TelescopeId);
            if (index >= 0)
                _data[index] = entity;
            Save();
        }
        private void SeedData()
        {
            var allObservatoryIds = Lists.observatoryDtos.Select(o => o.Id).ToList();

            Lists.telescopeDtos.Clear();
            _data.Add(new TelescopeDto
            {
                TelescopeId = Guid.NewGuid(),
                Type = TelescopeType.REFRACTING,
                Label = "Main Scope",
                Precision = 10.0,
                Observatories = new List<Guid>()
            });
            _data.Add(new TelescopeDto
            {
                TelescopeId = Guid.NewGuid(),
                Type = TelescopeType.REFLECTING,
                Label = "Side Reflector",
                Precision = 7.5,
                Observatories = new List<Guid>()
            });
            _data.Add(new TelescopeDto
            {
                TelescopeId = Guid.NewGuid(),
                Type = TelescopeType.CATADIOPTRIC,
                Label = "Wide Field",
                Precision = 5.0,
                Observatories = new List<Guid>()
            });

            Lists.telescopeDtos = _data;
        }
    }
}
