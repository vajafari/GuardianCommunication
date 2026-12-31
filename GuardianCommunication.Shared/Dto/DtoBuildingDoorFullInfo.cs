using System;
using GuardianCommunication.Shared.Definition;

namespace GuardianCommunication.Shared.Dto
{
    /// <summary>
    /// درب، از جدول core.BuildingDoor گاردین.
    /// هر درب روی یک برد کنترلر گاردین است و کاربری تردد از خود درب می آید؛ ریدر فقط تردد را تشخیص می دهد
    /// </summary>
    public class DtoBuildingDoorFullInfo : DtoDatabaseEntityBase
    {
        /// <summary>
        /// برد درب
        /// </summary>
        public Guid DeviceId { get; set; }

        public int DoorNumber { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }

        /// <summary>
        /// کاربری درب
        /// </summary>
        public DoorUsageEnumeration DoorUsage { get; set; }

        /// <summary>
        /// دستگاه ریدر درب
        /// </summary>
        public Guid? ReaderDeviceId { get; set; }

        /// <summary>
        /// دوربین پلاک خوان درب پارکینگ
        /// </summary>
        public Guid? ReaderCameraId { get; set; }

        /// <summary>
        /// ساختمان محل نصب ریدر درب: ساختمان دستگاه، و برای دربی که فقط دوربین دارد ساختمان دوربین
        /// </summary>
        public Guid ReaderBuildingId { get; set; }
    }
}
