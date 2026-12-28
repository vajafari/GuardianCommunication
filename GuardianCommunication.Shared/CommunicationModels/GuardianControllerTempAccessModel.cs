using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using GuardianCommunication.Shared.HardwareDefinition;

namespace GuardianCommunication.Shared.CommunicationModels
{
    /// <summary>
    /// یک دسترسی موقت شخص برای ارسال یا حذف جداگانه روی برد
    /// </summary>
    [DataContract]
    public class GuardianControllerTempAccessModel
    {
        /// <summary>
        /// شناسه دسترسی موقت
        /// </summary>
        [DataMember]
        public Guid TempAccessId { get; set; }

        /// <summary>
        /// شماره شخص روی دستگاه
        /// </summary>
        [DataMember]
        public long PersonNumberOnDevice { get; set; }

        [DataMember]
        public Guid AccessLevelId { get; set; }

        [DataMember]
        public Guid? CalendarId { get; set; }

        /// <summary>
        /// شروع اعتبار (زمان محلی)
        /// </summary>
        [DataMember]
        public DateTime StartDateTime { get; set; }

        /// <summary>
        /// پایان اعتبار (زمان محلی)؛ خالی یعنی بدون پایان (دسترسی موقتی که فقط سقف تردد دارد)
        /// </summary>
        [DataMember]
        public DateTime? EndDateTime { get; set; }

        /// <summary>
        /// سقف تعداد تردد
        /// </summary>
        [DataMember]
        public int? AttendanceCount { get; set; }

        /// <summary>
        /// درب های شمارش روی همین برد: فقط عبور از این درب ها از سقف تردد کم می کند؛ بدون سقف تردد خالی است
        /// </summary>
        [DataMember]
        public List<Guid> CountingDoorIds { get; set; }

        /// <summary>
        /// نوع ترددی که روی درب های شمارش شمرده می شود (ورود، خروج یا ورود و خروج)؛ بدون سقف تردد خالی است
        /// </summary>
        [DataMember]
        public DeviceIoTypeEnumeration? CountingIoType { get; set; }

        /// <summary>
        /// شناسه طبقه های آسانسوری که این دسترسی می دهد. برد طبقه ای را که هیچ درب آسانسورش آن را ندارد نادیده می گیرد
        /// </summary>
        [DataMember]
        public List<Guid> ElevatorFloorIds { get; set; }
    }
}
