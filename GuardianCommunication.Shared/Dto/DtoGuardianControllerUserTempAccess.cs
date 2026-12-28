using System;
using System.Collections.Generic;
using GuardianCommunication.Shared.HardwareDefinition;

namespace GuardianCommunication.Shared.Dto
{
    /// <summary>
    /// دسترسی موقت کاربر روی برد (همراه اطلاعات کاربر)
    /// </summary>
    public class DtoGuardianControllerUserTempAccess
    {
        /// <summary>
        /// شناسه دسترسی موقت
        /// </summary>
        public Guid TempAccessId { get; set; }

        public Guid AccessLevelId { get; set; }

        public Guid? CalendarId { get; set; }

        /// <summary>
        /// شروع اعتبار (زمان محلی)
        /// </summary>
        public DateTime StartDateTime { get; set; }

        /// <summary>
        /// پایان اعتبار (زمان محلی)؛ خالی یعنی بدون پایان (دسترسی موقتی که فقط سقف تردد دارد، یا قراردادی که تاریخ پایان ندارد)
        /// </summary>
        public DateTime? EndDateTime { get; set; }

        /// <summary>
        /// سقف تعداد تردد
        /// </summary>
        public int? AttendanceCount { get; set; }

        /// <summary>
        /// درب های شمارش روی همین برد: فقط عبور از این درب ها از سقف تردد کم می کند؛ بدون سقف تردد خالی است
        /// </summary>
        public List<Guid> CountingDoorIds { get; set; } = [];

        /// <summary>
        /// نوع ترددی که روی درب های شمارش شمرده می شود (ورود، خروج یا ورود و خروج)؛ بدون سقف تردد خالی است
        /// </summary>
        public DeviceIoTypeEnumeration? CountingIoType { get; set; }

        /// <summary>
        /// شناسه طبقه های آسانسوری که این دسترسی می دهد. برد طبقه ای را که هیچ درب آسانسورش آن را ندارد نادیده می گیرد
        /// </summary>
        public List<Guid> ElevatorFloorIds { get; set; } = [];
    }
}
