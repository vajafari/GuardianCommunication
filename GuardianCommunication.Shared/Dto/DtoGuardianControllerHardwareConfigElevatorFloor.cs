using System;

namespace GuardianCommunication.Shared.Dto
{
    /// <summary>
    /// یک طبقه آسانسور درب آسانسور؛ دسترسی‌ها فقط شناسه طبقه را دارند و برد شماره سخت‌افزاری را از همین فهرست پیدا می‌کند
    /// </summary>
    public class DtoGuardianControllerHardwareConfigElevatorFloor
    {
        /// <summary>
        /// شناسه طبقه در گاردین
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// شماره خروجی طبقه روی سخت‌افزار آسانسور
        /// </summary>
        public int HardwareFloorNumber { get; set; }

        public string Title { get; set; }

        /// <summary>
        /// دکمه طبقه همیشه و بدون کارت آزاد است
        /// </summary>
        public bool IsAlwaysFree { get; set; }
    }
}
