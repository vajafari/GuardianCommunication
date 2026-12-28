using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using GuardianCommunication.Shared.Definition;

namespace GuardianCommunication.Hardware.GuardianController.Model
{
    /// <summary>
    /// فرمان طبقه‌های آسانسور؛ بدنه POST api/v1/doors/floors/control در Standalone و محتوای دستور GuardianControllerElevatorFloorControl در Push.
    /// فقط حالت همین طبقه‌ها روی همین درب عوض می‌شود و تا فرمان «عادی» می‌ماند؛ این فرمان از «همیشه آزاد»، تقویم درب و دسترسی‌ها قوی‌تر است
    /// </summary>
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class GuardianControllerElevatorFloorControlCommunicationModel
    {
        /// <summary>
        /// شناسه درب آسانسور
        /// </summary>
        public Guid door_id { get; set; }

        public List<Guid> elevator_floor_ids { get; set; }

        /// <summary>
        /// 2 آزاد (دکمه برای همه کار می‌کند)، 3 قفل (دکمه برای هیچ کس کار نمی‌کند)، 4 عادی
        /// </summary>
        public GuardianControllerElevatorFloorStateEnumeration state { get; set; }
    }
}
