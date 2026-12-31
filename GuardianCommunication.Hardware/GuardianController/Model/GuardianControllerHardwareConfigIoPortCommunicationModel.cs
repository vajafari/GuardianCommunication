using System;
using System.Diagnostics.CodeAnalysis;
using GuardianCommunication.Shared.Definition;

namespace GuardianCommunication.Hardware.GuardianController.Model
{
    /// <summary>
    /// ورودی/خروجی برد؛ ورودی/خروجی که هیچ دربی به آن ارجاع نمی‌دهد مال کل برد است
    /// </summary>
    [SuppressMessage("ReSharper", "InconsistentNaming")]
    public class GuardianControllerHardwareConfigIoPortCommunicationModel
    {
        public Guid id { get; set; }

        /// <summary>
        /// نشانی فیزیکی ورودی/خروجی روی برد
        /// </summary>
        public int io_number { get; set; }

        /// <summary>
        /// نقش ورودی/خروجی: 1 کنتاکت درب، 2 دتکتور آتش، 3 سنسور شکست شیشه، 4 شستی خروج، 5 دتکتور دود، 6 خروجی جانبی
        /// </summary>
        public GuardianControllerGpioTypeEnumeration io_type { get; set; }

        /// <summary>
        /// جهت پورت: 1 ورودی، 2 خروجی
        /// </summary>
        public GuardianControllerIoDirectionEnumeration io_direction { get; set; }

        public GuardianControllerContactTypeEnumeration contact_type { get; set; }
        public string title { get; set; }
    }
}
