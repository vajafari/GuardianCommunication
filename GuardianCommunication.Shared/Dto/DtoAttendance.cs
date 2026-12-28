using System;
using GuardianCommunication.Shared.Definition;
using GuardianCommunication.Shared.HardwareDefinition;

namespace GuardianCommunication.Shared.Dto
{
    public class DtoAttendance : DtoDatabaseEntityBase
    {

        public long UserIdOnDevice { get; set; }
        public long? LogIdOnDevice { get; set; }
        public DateTime AttendanceDateTime { get; set; }
        public Guid? DeviceId { get; set; }
        public Guid? CameraId { get; set; }
        public Guid? ReaderDeviceId { get; set; }
        public Guid? DoorId { get; set; }
        /// <summary>
        /// ساختمان ریدر یا دستگاهی که تردد را خوانده است
        /// </summary>
        public Guid BuildingId { get; set; }
        public int? VerificationStyle { get; set; }
        public string RfCardNumber { get; set; }
        public int? StatusCode { get; set; }
        public bool IsSentToGuardian { get; set; }
        public int SentToGuardianRetryCount { get; set; }

        /// <summary>
        /// کاربری درب تردد؛ تردد بدون درب، ورود و خروج اشخاص است
        /// </summary>
        public DoorUsageEnumeration DoorUsage { get; set; } = DoorUsageEnumeration.Normal;

        /// <summary>
        /// جهت درب تردد؛ تردد بدون درب جهت ندارد
        /// </summary>
        public DeviceIoTypeEnumeration IoType { get; set; }

        public AttendanceSourceEnumeration AttendanceSource { get; set; }
        public DeviceAttendanceIoRetrieveTypeEnumeration? DeviceAttendanceIoRetrieveType { get; set; }

        public short DoorUsageNumber => (short)DoorUsage;
        public short IoTypeNumber => (short)IoType;
        public int? DeviceAttendanceIoRetrieveTypeNumber => (int?)DeviceAttendanceIoRetrieveType;
        public int AttendanceSourceNumber => (int)AttendanceSource;

    }
}