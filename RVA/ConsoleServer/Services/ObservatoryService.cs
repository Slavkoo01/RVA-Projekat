using Common.Adapter;
using Common.Contracts;
using Common.Dtos;
using Common.Enums;
using Common.Logging;
using ConsoleServer.DataStore.DataStoreStrategyPicker;
using ConsoleServer.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;

namespace ConsoleServer.Services
{
    // Because it's single it might lead to some thread unsafety because all the clients are using one instance of this service class
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.Single)]
    public class ObservatoryService : IObservatoryService
    {
        private readonly object _sync = new object();
        private readonly IRepository<ObservatoryDto> _repo;
        private readonly IRepository<TelescopeDto> _telescopeRepo;
        private readonly IRepository<LocationDto> _locationRepo;
        private readonly IRepository<SatelliteDto> _sateliteRepo;

        private readonly IStrategyPicker<ObservatoryDto> _picker;
        private readonly IStrategyPicker<TelescopeDto> _telescopePicker;
        private readonly IStrategyPicker<LocationDto> _locationPicker;
        private readonly IStrategyPicker<SatelliteDto> _satelitePicker;

        public string Test() { return "Service is operational."; }

        public ObservatoryService()
        {
            try
            {
                //The order is importent

                // Telescope repo
                _telescopePicker = new TelescopStrategyPicker();
                var telStrategy = _telescopePicker.Choose();
                _telescopeRepo = new TelescopRepository(telStrategy);

                // Location repo
                _locationPicker = new LocationStrategyPicker();
                var locStrategy = _locationPicker.Choose();
                _locationRepo = new LocationRepository(locStrategy);

                // Observatory repo
                _picker = new ObservatoryStrategyPicker();
                var obsStrategy = _picker.Choose();
                _repo = new ObservatoryRepository(obsStrategy);

                // Satelite repo
                _satelitePicker = new SateliteStrategyPicker();
                var satStrategy = _satelitePicker.Choose();
                _sateliteRepo = new SateliteRepository(satStrategy);

                // --- NEW: force initial load of satellites so file is read now (avoids "repo never used" problem) ---
                try
                {
                    var loadedSats = _sateliteRepo.GetAll();
                    Logger.ServerInfo($"Satelite repository initialized, loaded {loadedSats?.Count ?? 0} satellites.");
                }
                catch (Exception exLoad)
                {
                    // Log but don't throw further — still allow service to start
                    Logger.ServerWarn($"Could not preload satellites from repository: {exLoad.Message}");
                }

                Logger.ServerInfo("ObservatoryService initialized successfully.");
            }
            catch (Exception ex)
            {
                Logger.ServerFatal($"Failed to initialize ObservatoryService: {ex.Message}");
                throw;
            }
        }

        public List<ObservatoryDto> GetAll()
        {
            try
            {
                var list = _repo.GetAll();
                Logger.ServerInfo($"GetAll called. Returning {list.Count} observatories.");
                return list;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"Error in GetAll: {ex}");
                throw;
            }
        }

        public List<ObservatoryDto> Search(string query)
        {
            try
            {
                query = query?.ToLower() ?? "";
                Logger.ServerDebug($"Search called with query: '{query}'");

                var list = _repo.GetAll().FindAll(o =>
                    o.Name.ToLower().Contains(query) ||
                    o.ObservedObject.ToLower().Contains(query));

                if (list.Count == 0)
                {
                    Logger.ServerWarn($"Search found no results for query '{query}'.");
                }
                else
                {
                    Logger.ServerInfo($"Search found {list.Count} items for query '{query}'.");
                }

                return list;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"Error in Search('{query}'): {ex}");
                throw;
            }
        }

        public ObservatoryDto Add(ObservatoryDto dto)
        {
            try
            {
                dto.Id = Guid.NewGuid();
                _repo.Add(dto);
                _repo.Save();

                Logger.ServerInfo($"Add called. Added new observatory with ID {dto.Id}.");
                return dto;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"Error in Add: {ex}");
                throw;
            }
        }

        public ObservatoryDto Update(ObservatoryDto dto)
        {
            try
            {
                if (_repo.GetById(dto.Id) == null)
                {
                    Logger.ServerWarn($"Update failed: Observatory with ID {dto.Id} not found.");
                    return null;
                }

                _repo.Update(dto);
                _repo.Save();
                Logger.ServerInfo($"Update called. Updated observatory with ID {dto.Id}.");
                return dto;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"Error in Update({dto.Id}): {ex}");
                throw;
            }
        }

        public bool Delete(Guid id)
        {
            try
            {
                if (_repo.GetById(id) == null)
                {
                    Logger.ServerWarn($"Delete failed: Observatory with ID {id} not found.");
                    return false;
                }

                _repo.Delete(id);
                _repo.Save();

                Logger.ServerInfo($"Delete called. Observatory with ID {id} removed.");
                return true;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"Error in Delete({id}): {ex}");
                throw;
            }
        }



        public void AddSatelliteObservation(SatelliteObservationDto obs, SatelliteDto sat)
        {
            try
            {
                if (obs == null || sat == null)
                {
                    Logger.ServerWarn("AddSatelliteObservation failed: null observation or satellite.");
                    return;
                }

                var adapter = new SatelliteAdapter(obs, sat);
                var result = adapter.ToResult();
                if (result?.Observatory == null)
                {
                    Logger.ServerWarn("SatelliteAdapter produced no observatory.");
                    return;
                }

                lock (_sync)
                {
                    // --- telescope: try find existing by label (case-insensitive) ---
                    TelescopeDto telescopeToUse = null;
                    var label = result.TelescopeToCreate?.Label;
                    if (!string.IsNullOrWhiteSpace(label))
                    {
                        telescopeToUse = _telescopeRepo.GetAll()
                            .FirstOrDefault(t => string.Equals(t.Label, label, StringComparison.OrdinalIgnoreCase));
                    }

                    if (telescopeToUse == null && result.TelescopeToCreate != null)
                    {
                        // create new telescope
                        telescopeToUse = CreateTelescope(result.TelescopeToCreate);
                    }

                    // --- location: try find existing by coordinates (small tolerance) ---
                    LocationDto locationToUse = null;
                    var newLoc = result.LocationToCreate;
                    if (newLoc != null)
                    {
                        const double eps = 1e-4;
                        locationToUse = _locationRepo.GetAll()
                            .FirstOrDefault(l => Math.Abs(l.Latitude - newLoc.Latitude) <= eps && Math.Abs(l.Longitude - newLoc.Longitude) <= eps);

                        if (locationToUse == null)
                        {
                            locationToUse = CreateLocation(newLoc);
                        }
                    }

                    // --- persist/ensure satellite is stored in satellite repo ---
                    SatelliteDto savedSatellite = null;
                    try
                    {
                        // Try by SatelliteId first
                        if (sat.SatelliteId != Guid.Empty)
                        {
                            savedSatellite = _sateliteRepo.GetById(sat.SatelliteId);
                        }

                        // If not found by id, try by Designation (case-insensitive)
                        if (savedSatellite == null && !string.IsNullOrWhiteSpace(sat.Designation))
                        {
                            savedSatellite = _sateliteRepo.GetAll()
                                .FirstOrDefault(s => string.Equals(s.Designation, sat.Designation, StringComparison.OrdinalIgnoreCase));
                        }

                        if (savedSatellite == null)
                        {
                            // new satellite -> ensure id and save
                            if (sat.SatelliteId == Guid.Empty) sat.SatelliteId = Guid.NewGuid();

                            var toAdd = new SatelliteDto
                            {
                                SatelliteId = sat.SatelliteId,
                                Designation = sat.Designation,
                                Position = sat.Position,
                                Altitude = sat.Altitude,
                                Target = sat.Target,
                                Timestamp = sat.Timestamp,
                                Telescope = sat.Telescope
                            };

                            _sateliteRepo.Add(toAdd);
                            _sateliteRepo.Save();
                            savedSatellite = toAdd;

                            Logger.ServerInfo($"CreateSatellite: created satellite {savedSatellite.SatelliteId} ('{savedSatellite.Designation}').");
                        }
                        else
                        {
                            // update existing satellite fields with incoming values (non-destructive)
                            var needUpdate = false;
                            if (!string.Equals(savedSatellite.Designation, sat.Designation, StringComparison.Ordinal))
                            {
                                savedSatellite.Designation = sat.Designation;
                                needUpdate = true;
                            }
                            if (!string.Equals(savedSatellite.Position, sat.Position, StringComparison.Ordinal))
                            {
                                savedSatellite.Position = sat.Position;
                                needUpdate = true;
                            }
                            if (Math.Abs(savedSatellite.Altitude - sat.Altitude) > double.Epsilon)
                            {
                                savedSatellite.Altitude = sat.Altitude;
                                needUpdate = true;
                            }
                            if (sat.Timestamp != default && savedSatellite.Timestamp != sat.Timestamp)
                            {
                                savedSatellite.Timestamp = sat.Timestamp;
                                needUpdate = true;
                            }
                            if (!string.IsNullOrWhiteSpace(sat.Telescope) && savedSatellite.Telescope != sat.Telescope)
                            {
                                savedSatellite.Telescope = sat.Telescope;
                                needUpdate = true;
                            }

                            if (needUpdate)
                            {
                                _sateliteRepo.Update(savedSatellite);
                                _sateliteRepo.Save();
                                Logger.ServerInfo($"UpdateSatellite: updated satellite {savedSatellite.SatelliteId} ('{savedSatellite.Designation}').");
                            }
                        }

                        // --- NEW: keep in-memory static list in sync for quick UI/debug display ---
                        try
                        {
                            if (savedSatellite != null)
                            {
                                lock (_sync)
                                {
                                    var existing = Lists.satelliteDtos
                                        .FirstOrDefault(x => x.SatelliteId == savedSatellite.SatelliteId);
                                    if (existing == null)
                                    {
                                        // add a copy to avoid accidental shared references
                                        var copy = new SatelliteDto
                                        {
                                            SatelliteId = savedSatellite.SatelliteId,
                                            Designation = savedSatellite.Designation,
                                            Position = savedSatellite.Position,
                                            Altitude = savedSatellite.Altitude,
                                            Target = savedSatellite.Target,
                                            Timestamp = savedSatellite.Timestamp,
                                            Telescope = savedSatellite.Telescope
                                        };
                                        Lists.satelliteDtos.Add(copy);
                                    }
                                    else
                                    {
                                        // update fields
                                        existing.Designation = savedSatellite.Designation;
                                        existing.Position = savedSatellite.Position;
                                        existing.Altitude = savedSatellite.Altitude;
                                        existing.Target = savedSatellite.Target;
                                        existing.Timestamp = savedSatellite.Timestamp;
                                        existing.Telescope = savedSatellite.Telescope;
                                    }
                                }
                            }
                        }
                        catch (Exception exMem)
                        {
                            Logger.ServerWarn($"Failed to update in-memory satellite list: {exMem.Message}");
                        }
                    }
                    catch (Exception exSat)
                    {
                        Logger.ServerWarn($"Failed to persist satellite data: {exSat.Message}");
                        // continue — we still want to create the observatory even if satellite persistence failed
                    }

                    // --- finalize observatory, point to chosen telescope/location ---
                    var obsDto = result.Observatory;
                    if (telescopeToUse != null) obsDto.TelescopeId = telescopeToUse.TelescopeId;
                    if (locationToUse != null) obsDto.LocationId = locationToUse.LocationId;

                    // create observatory (uses repo + Save)
                    var created = CreateObservatory(obsDto);

                    // update reverse references on created telescope/location
                    if (telescopeToUse != null)
                    {
                        if (telescopeToUse.Observatories == null) telescopeToUse.Observatories = new List<Guid>();
                        if (!telescopeToUse.Observatories.Contains(created.Id))
                        {
                            telescopeToUse.Observatories.Add(created.Id);
                            _telescopeRepo.Update(telescopeToUse);
                            _telescopeRepo.Save();
                        }
                    }

                    if (locationToUse != null)
                    {
                        if (locationToUse.Observatories == null) locationToUse.Observatories = new List<Guid>();
                        if (!locationToUse.Observatories.Contains(created.Id))
                        {
                            locationToUse.Observatories.Add(created.Id);
                            _locationRepo.Update(locationToUse);
                            _locationRepo.Save();
                        }
                    }

                    Logger.ServerInfo($"AddSatelliteObservation added observation via satellite '{sat.Designation}' as observatory {created.Id}.");
                }
            }
            catch (Exception ex)
            {
                Logger.ServerError($"Error in AddSatelliteObservation: {ex}");
                throw;
            }
        }


        public ObservatoryDto AdvanceState(Guid id)
        {
            try
            {
                var obs = _repo.GetById(id);
                if (obs == null)
                {
                    Logger.ServerWarn($"AdvanceState failed: Observatory with ID {id} not found.");
                    return null;
                }

                Logger.ServerDebug($"AdvanceState called for ID {id}. Current state: {obs.State}");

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

                Logger.ServerInfo($"AdvanceState: Observatory {id} moved to {obs.State}.");
                return obs;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"Error in AdvanceState({id}): {ex}");
                throw;
            }
        }

        // --- Correct implementations using the right repositories ---
        public List<TelescopeDto> GetAllTelescopes()
        {
            try
            {
                var result = _telescopeRepo.GetAll();
                Logger.ServerInfo($"GetAllTelescopes called. Returning {result.Count} telescopes.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"GetAllTelescopes failed: {ex}");
                throw;
            }
        }

        public List<LocationDto> GetAllLocations()
        {
            try
            {
                var result = _locationRepo.GetAll();
                Logger.ServerInfo($"GetAllLocations called. Returning {result.Count} locations.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"GetAllLocations failed: {ex}");
                throw;
            }
        }

        public TelescopeDto CreateTelescope(TelescopeDto dto)
        {
            try
            {
                if (dto == null) throw new ArgumentNullException(nameof(dto));

                lock (_sync)
                {
                    if (dto.TelescopeId == Guid.Empty) dto.TelescopeId = Guid.NewGuid();

                    // optionally ensure required fields
                    if (string.IsNullOrWhiteSpace(dto.Label)) dto.Label = $"Telescope-{dto.TelescopeId}";

                    _telescopeRepo.Add(dto);
                    _telescopeRepo.Save();
                }

                Logger.ServerInfo($"CreateTelescope: created telescope {dto.TelescopeId} ('{dto.Label}').");
                return dto;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"CreateTelescope failed: {ex}");
                throw;
            }
        }

        public LocationDto CreateLocation(LocationDto dto)
        {
            try
            {
                if (dto == null) throw new ArgumentNullException(nameof(dto));

                lock (_sync)
                {
                    if (dto.LocationId == Guid.Empty) dto.LocationId = Guid.NewGuid();

                    if (dto.Observatories == null) dto.Observatories = new List<Guid>();

                    _locationRepo.Add(dto);
                    _locationRepo.Save();
                }

                Logger.ServerInfo($"CreateLocation: created location {dto.LocationId} (coords {dto.Latitude:F4}, {dto.Longitude:F4}).");
                return dto;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"CreateLocation failed: {ex}");
                throw;
            }
        }

        public ObservatoryDto CreateObservatory(ObservatoryDto dto)
        {
            try
            {
                if (dto == null) throw new ArgumentNullException(nameof(dto));

                lock (_sync)
                {
                    if (dto.Id == Guid.Empty) dto.Id = Guid.NewGuid();

                    // Ensure referenced telescope/location exist - log warning if not
                    var telExists = _telescopeRepo.GetById(dto.TelescopeId) != null;
                    var locExists = _locationRepo.GetById(dto.LocationId) != null;

                    if (!telExists)
                    {
                        Logger.ServerWarn($"CreateObservatory: referenced TelescopeId {dto.TelescopeId} not found. Observatory will still be created.");
                    }

                    if (!locExists)
                    {
                        Logger.ServerWarn($"CreateObservatory: referenced LocationId {dto.LocationId} not found. Observatory will still be created.");
                    }

                    // set sensible defaults if needed
                    if (dto.ObservationDate == DateTime.MinValue) dto.ObservationDate = DateTime.Now;
                    _repo.Add(dto);
                    _repo.Save();
                }

                Logger.ServerInfo($"CreateObservatory: created observatory {dto.Id} ('{dto.Name}').");
                return dto;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"CreateObservatory failed: {ex}");
                throw;
            }
        }

        // --------------------------
        // Satellite CRUD (NEW API)
        // --------------------------
        public List<SatelliteDto> GetAllSatellites()
        {
            try
            {
                var result = _sateliteRepo.GetAll();
                Logger.ServerInfo($"GetAllSatellites called. Returning {result.Count} satellites.");
                return result;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"GetAllSatellites failed: {ex}");
                throw;
            }
        }

        public SatelliteDto GetSatelliteById(Guid id)
        {
            try
            {
                var result = _sateliteRepo.GetById(id);
                return result;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"GetSatelliteById failed: {ex}");
                throw;
            }
        }

        public SatelliteDto CreateSatellite(SatelliteDto dto)
        {
            try
            {
                if (dto == null) throw new ArgumentNullException(nameof(dto));

                lock (_sync)
                {
                    if (dto.SatelliteId == Guid.Empty) dto.SatelliteId = Guid.NewGuid();
                    _sateliteRepo.Add(dto);
                    _sateliteRepo.Save();
                }

                Logger.ServerInfo($"CreateSatellite: created satellite {dto.SatelliteId} ('{dto.Designation}').");
                return dto;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"CreateSatellite failed: {ex}");
                throw;
            }
        }

        public SatelliteDto UpdateSatellite(SatelliteDto dto)
        {
            try
            {
                if (dto == null) throw new ArgumentNullException(nameof(dto));
                var existing = _sateliteRepo.GetById(dto.SatelliteId);
                if (existing == null)
                {
                    Logger.ServerWarn($"UpdateSatellite failed: Satellite {dto.SatelliteId} not found.");
                    return null;
                }

                _sateliteRepo.Update(dto);
                _sateliteRepo.Save();
                Logger.ServerInfo($"UpdateSatellite: updated satellite {dto.SatelliteId} ('{dto.Designation}').");
                return dto;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"UpdateSatellite failed: {ex}");
                throw;
            }
        }

        public bool DeleteSatellite(Guid id)
        {
            try
            {
                var existing = _sateliteRepo.GetById(id);
                if (existing == null)
                {
                    Logger.ServerWarn($"DeleteSatellite failed: Satellite {id} not found.");
                    return false;
                }

                _sateliteRepo.Delete(id);
                _sateliteRepo.Save();
                Logger.ServerInfo($"DeleteSatellite: removed satellite {id}.");
                return true;
            }
            catch (Exception ex)
            {
                Logger.ServerError($"DeleteSatellite failed: {ex}");
                throw;
            }
        }
    }
}
