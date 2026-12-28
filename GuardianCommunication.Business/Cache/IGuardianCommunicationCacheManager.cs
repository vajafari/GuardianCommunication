using System;
using GuardianCommunication.Shared.Dto;

namespace GuardianCommunication.Business.Cache
{
    public interface IGuardianCommunicationCacheManager
    {
       
        #region Device

        DtoDevice GetDeviceById(Guid deviceId);

        /// <summary>
        /// حافظه دستگاه ها را خالی می کند؛ هر دستگاه بار بعد دوباره از دیتابیس خوانده می شود
        /// </summary>
        void ResetDeviceCache();

        #endregion

        #region BuildingDoor

        DtoBuildingDoorFullInfo GetBuildingDoorById(Guid buildingDoorId);

        /// <summary>
        /// حافظه درب ها را خالی می کند؛ هر درب بار بعد دوباره از دیتابیس خوانده می شود
        /// </summary>
        void ResetBuildingDoorCache();

        #endregion

        #region SystemConfig

        DtoSystemConfig GetSystemConfigCache();

        #endregion

    }
}
