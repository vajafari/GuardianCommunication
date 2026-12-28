using System;
using System.Collections.Generic;
using System.Linq;
using GuardianCommunication.Data.Repository;
using GuardianCommunication.Shared.CacheManagement;
using GuardianCommunication.Shared.Dto;
using GuardianCommunication.Shared.Filter;
using GuardianCommunication.Shared.SearchDataWrapper;

namespace GuardianCommunication.Business.Cache
{
    public class GuardianCommunicationInMemoryCacheWrapper : IGuardianCommunicationCacheManager
    {

        #region Singleton

        public static GuardianCommunicationInMemoryCacheWrapper Instance { get; }

        static GuardianCommunicationInMemoryCacheWrapper()
        {
            Instance = new GuardianCommunicationInMemoryCacheWrapper();
        }

        private GuardianCommunicationInMemoryCacheWrapper()
        {
        }

        #endregion

        // Private cache managers
        private ICacheManager<DtoDevice> DeviceManager { get; set; } = new DictionaryBaseCacheManager<DtoDevice>();
        private ICacheManager<DtoBuildingDoorFullInfo> BuildingDoorManager { get; set; } = new DictionaryBaseCacheManager<DtoBuildingDoorFullInfo>();
        private List<DtoHookDefinition> _hookDefinitions = null;
        private DtoSystemConfig _systemConfig;
        
        
        // Per-entity-type fetch locks: prevent duplicate DB reads on concurrent cache misses
        private readonly object _deviceFetchLock = new object();
        private readonly object _buildingDoorFetchLock = new object();
        private readonly object _hookDefinitionFetchLock = new object();
        
        #region Device

        public DtoDevice GetDeviceById(Guid deviceId)
        {
            var cached = DeviceManager.GetCacheItem(deviceId.ToString());
            if (cached != null) return cached;

            lock (_deviceFetchLock)
            {

                cached = DeviceManager.GetCacheItem(deviceId.ToString());
                if (cached != null) return cached;
                var repositoryFactory = new RepositoryFactory();
                var item = (repositoryFactory.GetDeviceRepository().SearchFullInfo
                    (new PagingData<DeviceFilter, DeviceSortEnumeration>
                    {
                        Filter = new DeviceFilter
                        {
                            Ids = new List<Guid>() { deviceId }
                        }
                    })).FirstOrDefault();
                if (item != null)
                {
                    DeviceManager.AddItem(item.Id.ToString(), item);
                    return item;
                }
                return null;
            }
        }

        public void ResetDeviceCache()
        {
            // قفل خواندن: دستگاهی که همین حالا با مشخصات قبلی خوانده می شود وارد حافظه تازه نشود
            lock (_deviceFetchLock)
            {
                DeviceManager = new DictionaryBaseCacheManager<DtoDevice>();
            }
        }

        #endregion

        #region BuildingDoor

        public DtoBuildingDoorFullInfo GetBuildingDoorById(Guid buildingDoorId)
        {
            var cached = BuildingDoorManager.GetCacheItem(buildingDoorId.ToString());
            if (cached != null) return cached;

            lock (_buildingDoorFetchLock)
            {

                cached = BuildingDoorManager.GetCacheItem(buildingDoorId.ToString());
                if (cached != null) return cached;
                var repositoryFactory = new RepositoryFactory();
                var item = (repositoryFactory.GetBuildingDoorRepository().Search
                (new PagingData<BuildingDoorFilter, BuildingDoorSortEnumeration>
                {
                    Filter = new BuildingDoorFilter
                    {
                        Ids = new List<Guid>() { buildingDoorId }
                    }
                })).FirstOrDefault();
                if (item != null)
                {
                    BuildingDoorManager.AddItem(item.Id.ToString(), item);
                    return item;
                }
                return null;
            }
        }

        public void ResetBuildingDoorCache()
        {
            lock (_buildingDoorFetchLock)
            {
                BuildingDoorManager = new DictionaryBaseCacheManager<DtoBuildingDoorFullInfo>();
            }
        }

        #endregion

        #region HookDefinition

        public List<DtoHookDefinition> GetHookDefinitions()
        {
            if (_hookDefinitions != null)
            {
                return _hookDefinitions;
            }
            lock (_hookDefinitionFetchLock)
            {
                var repositoryFactory = new RepositoryFactory();
                _hookDefinitions = repositoryFactory.GetHookDefinitionRepository().Search
                    (new PagingData<HookDefinitionFilter, HookDefinitionSortEnumeration>()) 
                           ?? new List<DtoHookDefinition>();
            }

            return _hookDefinitions;
        }

        #endregion

        #region System Config


        public DtoSystemConfig GetSystemConfigCache()
        {
            if (_systemConfig != null)
            {
                return _systemConfig;
            }

            return null;
        }

        public void SetSystemConfigCache(DtoSystemConfig systemConfig)
        {
            _systemConfig = systemConfig;
        }

        public void ResetSystemConfigCache()
        {
            _systemConfig = null;
        }

        

        #endregion
    }
}
