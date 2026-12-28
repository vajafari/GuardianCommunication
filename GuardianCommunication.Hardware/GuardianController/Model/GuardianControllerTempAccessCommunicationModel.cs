using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using GuardianCommunication.Shared.HardwareDefinition;

namespace GuardianCommunication.Hardware.GuardianController.Model
{
    /// <summary>
    /// دسترسی موقت: درب‌های یک سطح دسترسی در یک بازه، با تقویم و سقف تردد اختیاری؛ عضو فهرست بدنه POST api/v1/temp-accesses/upsert
    /// در Standalone و محتوای دستور GuardianControllerSetTempAccess در Push، و همراه کاربر در مدل کاربر.
    /// شمارنده تردد روی برد با شناسه همین دسترسی نگه داشته می‌شود و با ارسال دوباره صفر نمی‌شود.
    /// درب وقتی باز می‌شود که دست‌کم یکی از دسترسی‌های کاربر اجازه بدهد: اول دسترسی‌ای که روی آن درب سقف تردد ندارد به کار می‌رود
    /// و اگر نبود، فقط از یک دسترسی دارای سقف (آن که زودتر تمام می‌شود) یک تردد کم می‌شود
    /// </summary>
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class GuardianControllerTempAccessCommunicationModel
    {
        public Guid id { get; set; }

        /// <summary>
        /// شماره کاربر روی دستگاه
        /// </summary>
        public long user_id_on_device { get; set; }

        public Guid access_level_id { get; set; }
        public Guid? calendar_id { get; set; }

        /// <summary>
        /// شروع بازه به میلی‌ثانیه epoch (UTC)
        /// </summary>
        public long start_date { get; set; }

        /// <summary>
        /// پایان بازه به میلی‌ثانیه epoch (UTC)؛ خالی یعنی بدون پایان
        /// </summary>
        public long? end_date { get; set; }

        /// <summary>
        /// سقف تعداد تردد؛ خالی یعنی بدون سقف. وقتی پر شد فقط ترددهای شمردنی (درب شمارش با همان نوع تردد) با این دسترسی
        /// باز نمی‌شوند و بقیه درب‌های سطح تا پایان بازه باز می‌مانند
        /// </summary>
        public int? attendance_count { get; set; }

        /// <summary>
        /// درب‌های شمارش: فقط عبور از این درب‌ها شمرده می‌شود و درب‌های دیگر سطح بدون شمارش باز می‌مانند.
        /// بدون سقف تردد خالی است؛ با سقف همیشه پر فرستاده می‌شود و اگر خالی رسید یعنی همه درب‌های سطح شمرده می‌شوند
        /// </summary>
        public List<Guid> counting_door_ids { get; set; }

        /// <summary>
        /// نوع ترددی که شمرده می‌شود (1 ورود، 2 خروج، 3 ورود و خروج)؛ نوع هر تردد همان reader_io_type درب آن است
        /// و تردد درب «ورود و خروج» فقط با نوع 3 شمرده می‌شود. بدون سقف تردد خالی است
        /// </summary>
        public DeviceIoTypeEnumeration? counting_io_type { get; set; }

        /// <summary>
        /// طبقه‌های آسانسوری که این دسترسی می‌دهد. وقتی این دسترسی درب آسانسور را باز می‌کند دکمه همین طبقه‌ها فعال می‌شود؛
        /// طبقه‌ای که در elevator_floors آن درب نیست نادیده گرفته می‌شود
        /// </summary>
        public List<Guid> elevator_floor_ids { get; set; }
    }
}
