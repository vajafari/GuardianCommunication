using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using GuardianCommunication.Shared.Definition;
using GuardianCommunication.Shared.HardwareDefinition;

namespace GuardianCommunication.Hardware.GuardianController.Model
{
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class GuardianControllerHardwareConfigDoorCommunicationModel
    {
        /// <summary>
        /// شناسه درب در گاردین؛ برد همین را در تردد و رویداد درب می‌فرستد
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// فقط برای نمایش در UI برد؛ در ارتباط استفاده نمی‌شود و درب همه‌جا با id شناخته می‌شود
        /// </summary>
        public int door_number { get; set; }

        public string title { get; set; }

        /// <summary>
        /// کاربری درب: 1 ورود و خروج اشخاص، 2 آسانسور، 3 پارکینگ
        /// </summary>
        public DoorUsageEnumeration door_type { get; set; }

        /// <summary>
        /// همه طبقه‌های آسانسور این درب؛ برای هر درب دیگر خالی است.
        /// درب آسانسور با تردد مجاز به جای قفل، دکمه طبقه‌های مجاز کاربر را فعال می‌کند: اجتماع طبقه‌های همه دسترسی‌هایی که در همان لحظه
        /// این درب را برایش باز می‌کنند
        /// </summary>
        public List<GuardianControllerHardwareConfigElevatorFloorCommunicationModel> elevator_floors { get; set; }

        /// <summary>
        /// مدت باز ماندن قفل پس از تردد مجاز (ثانیه)؛ در درب آسانسور مدت فعال ماندن دکمه طبقه‌ها است
        /// </summary>
        public int unlock_duration { get; set; }

        /// <summary>
        /// مهلت باز ماندن درب پیش از هشدار (ثانیه)؛ خالی یعنی پیش‌فرض برد
        /// </summary>
        public int? door_held_timeout { get; set; }

        /// <summary>
        /// جهت تردد درب (1 ورود، 2 خروج، 3 ورود و خروج)؛ درب یک ریدر دارد و جهت آن همین است
        /// </summary>
        public DeviceIoTypeEnumeration reader_io_type { get; set; }

        /// <summary>
        /// برد برای هر تردد این درب از سرور اجازه می گیرد؛ فقط برای درب پارکینگ که ریدر دارد
        /// </summary>
        public bool match_on_server_enabled { get; set; }

        /// <summary>
        /// برد پیش از پرسیدن از سرور دسترسی را خودش هم بررسی می‌کند
        /// </summary>
        public bool match_on_server_local_check_enabled { get; set; }

        /// <summary>
        /// رله‌های درب؛ درب آسانسور می‌تواند هیچ رله‌ای نداشته باشد
        /// </summary>
        public List<Guid> relay_ids { get; set; }
        public Guid? wiegand_id { get; set; }
        public List<Guid> io_port_ids { get; set; }
        public GuardianControllerHardwareConfigDoorCalendarCommunicationModel door_calendar { get; set; }
        public GuardianControllerHardwareConfigMasterAccessPrimerCommunicationModel master_access_primer { get; set; }
    }
}
