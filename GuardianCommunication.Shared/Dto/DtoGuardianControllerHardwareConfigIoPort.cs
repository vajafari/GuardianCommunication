using System;
using GuardianCommunication.Shared.Definition;

namespace GuardianCommunication.Shared.Dto
{
    /// <summary>
    /// ورودی/خروجی برد؛ فقط کنتاکت درب و شستی خروج درب دارند
    /// </summary>
    public class DtoGuardianControllerHardwareConfigIoPort
    {
        /// <summary>
        /// شناسه در گاردین؛ شناسه ثابت همین قلم روی برد
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// دربی که ورودی/خروجی به آن وصل است؛ خالی یعنی ورودی/خروجی کل برد
        /// </summary>
        public Guid? DoorId { get; set; }

        /// <summary>
        /// شماره فیزیکی ورودی/خروجی روی برد
        /// </summary>
        public int IoNumber { get; set; }

        public GuardianControllerGpioTypeEnumeration GpioType { get; set; }

        /// <summary>
        /// جهت پورت: ورودی یا خروجی
        /// </summary>
        public GuardianControllerIoDirectionEnumeration IoDirection { get; set; }

        public GuardianControllerContactTypeEnumeration ContactType { get; set; }

        public string Title { get; set; }
    }
}
