using System;
using System.Diagnostics.CodeAnalysis;

namespace GuardianCommunication.Hardware.GuardianController.Model
{
    /// <summary>
    /// یک طبقه آسانسور درب آسانسور. گروه دسترسی، دسترسی موقت و فرمان طبقه فقط id طبقه را دارند
    /// و برد شماره سخت‌افزاری آن را از همین فهرست پیدا می‌کند
    /// </summary>
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class GuardianControllerHardwareConfigElevatorFloorCommunicationModel
    {
        /// <summary>
        /// شناسه طبقه در گاردین
        /// </summary>
        public Guid id { get; set; }

        /// <summary>
        /// شماره خروجی طبقه روی سخت‌افزار آسانسور؛ در یک آسانسور تکراری نیست
        /// </summary>
        public int hardware_floor_number { get; set; }

        /// <summary>
        /// فقط برای نمایش در UI برد
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// دکمه طبقه همیشه و بدون کارت آزاد است
        /// </summary>
        public bool is_always_free { get; set; }
    }
}
