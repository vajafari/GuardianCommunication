using GuardianCommunication.Business.Cache;
using GuardianCommunication.Data.Repository;
using GuardianCommunication.Hardware.GuardianController;
using GuardianCommunication.Hardware.Suprema;
using GuardianCommunication.Hardware.Timy;
using GuardianCommunication.Hardware.Virdi;
using GuardianCommunication.Hardware.Zk;
using GuardianCommunication.Shared.Dto;
using GuardianCommunication.Shared.Filter;
using GuardianCommunication.Shared.HardwareDefinition;
using GuardianCommunication.Shared.SearchDataWrapper;
using GuardianCommunication.Shared.SharedSettings;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GuardianCommunication.Business.Component
{
    public class DeviceComponent : BaseComponent
    {

        public DeviceComponent(RepositoryFactory repositoryFactory) : base(repositoryFactory)
        { }


        #region Device

        public List<DtoDevice> SearchDevice(PagingData<DeviceFilter, DeviceSortEnumeration> searchInfo)
        {
            return RepositoryFactory.GetDeviceRepository()
                .SearchFullInfo(searchInfo);
        }

        public DtoDevice GetDeviceCache(Guid deviceId)
        {
            return GuardianCommunicationInMemoryCacheWrapper.Instance.GetDeviceById(deviceId);
        }

        /// <summary>
        /// گاردین بعد از ثبت، ویرایش و حذف هر دستگاه این را صدا می زند (مثل پادیس).
        /// مشخصات دستگاه ها از این به بعد دوباره از دیتابیس خوانده می شود و فهرست تازه دستگاه ها به سرورهای Push داده می شود.
        /// بدون این کار، دستگاه تازه یا تغییر کرده تا راه اندازی دوباره سرویس با مشخصات قبلی کار می کند.
        /// </summary>
        public void ResetDeviceCache()
        {
            GuardianCommunicationInMemoryCacheWrapper.Instance.ResetDeviceCache();
            // درب، جهت تردد و ماژول ریدر خود را از دستگاه می گیرد
            GuardianCommunicationInMemoryCacheWrapper.Instance.ResetDeviceDoorCache();

            var allDevices = SearchDevice(new PagingData<DeviceFilter, DeviceSortEnumeration>());
            if (ApplicationEmbeddedInfo.ActiveProducers.HasFlag(ProducerEnumeration.Zk))
            {
                ZkServer.Instance.SetDeviceOnPushModeList(allDevices);
            }
            if (ApplicationEmbeddedInfo.ActiveProducers.HasFlag(ProducerEnumeration.Suprema))
            {
                if (ApplicationEmbeddedInfo.SupremaProducerVersions.Contains(SdkVersionEnumeration.SdkVersion1))
                {
                    SupremaSdk1Server.Instance.SetDeviceList(allDevices);
                }
                if (ApplicationEmbeddedInfo.SupremaProducerVersions.Contains(SdkVersionEnumeration.SdkVersion2))
                {
                    SupremaSdk2Server.Instance.SetDeviceList(allDevices);
                }
            }
            if (ApplicationEmbeddedInfo.ActiveProducers.HasFlag(ProducerEnumeration.Virdi))
            {
                VirdiServer.Instance.SetDeviceList(allDevices);
            }
            if (ApplicationEmbeddedInfo.ActiveProducers.HasFlag(ProducerEnumeration.Timy))
            {
                TimyServer.Instance.SetDeviceList(allDevices);
            }
            if (ApplicationEmbeddedInfo.ActiveProducers.HasFlag(ProducerEnumeration.Guardian))
            {
                GuardianControllerServer.Instance.SetDeviceList(allDevices);
            }
        }

        #endregion


        #region DeviceDoor

        public List<DtoDeviceDoorFullInfo> SearchDeviceDoor(PagingData<DeviceDoorFilter, DeviceDoorSortEnumeration> searchInfo)
        {
            return RepositoryFactory.GetDeviceDoorRepository()
                .Search(searchInfo);
        }

        public DtoDeviceDoorFullInfo GetDeviceDoorCache(Guid deviceDoorId)
        {
            return GuardianCommunicationInMemoryCacheWrapper.Instance.GetDeviceDoorById(deviceDoorId);
        }

        /// <summary>
        /// گاردین بعد از ثبت، ویرایش و حذف هر درب این را صدا می زند. مشخصات درب ها از این به بعد دوباره از دیتابیس خوانده می شود
        /// </summary>
        public void ResetDeviceDoorCache()
        {
            GuardianCommunicationInMemoryCacheWrapper.Instance.ResetDeviceDoorCache();
        }

        #endregion



        #region Device Communication Data

        internal void SaveDeviceCommunicationDataInfo(DtoDeviceCommunicationData entity)
        {
            var deviceInDatabase = GetDeviceCommunicationDataByDeviceIds
                (new List<Guid> { entity.DeviceId }).FirstOrDefault();
            if (deviceInDatabase != null)
            {
                RepositoryFactory.GetDeviceCommunicationDataRepository().Update(entity);
            }
            else
            {
                RepositoryFactory.GetDeviceCommunicationDataRepository().Insert(entity);
            }
        }

        internal List<DtoDeviceCommunicationData> GetDeviceCommunicationDataByDeviceIds(List<Guid> deviceIds)
        {
            return RepositoryFactory.GetDeviceCommunicationDataRepository().GetByDeviceIds(deviceIds);
        }

        #endregion

    }
}
