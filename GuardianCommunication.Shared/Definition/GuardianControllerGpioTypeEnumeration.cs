using System.Runtime.Serialization;

namespace GuardianCommunication.Shared.Definition
{
    /// <summary>
    /// نقش ورودی/خروجی برد کنترلر گاردین - هم‌شماره با گاردین؛ معادل io_type
    /// </summary>
    [DataContract]
    public enum GuardianControllerGpioTypeEnumeration : short
    {
        /// <summary>
        /// کنتاکت درب
        /// </summary>
        [EnumMember]
        DoorContact = 1,
        /// <summary>
        /// دتکتور آتش
        /// </summary>
        [EnumMember]
        FireDetector = 2,
        /// <summary>
        /// سنسور شکست شیشه
        /// </summary>
        [EnumMember]
        GlassBreak = 3,
        /// <summary>
        /// شستی خروج
        /// </summary>
        [EnumMember]
        ExitButton = 4,
        /// <summary>
        /// دتکتور دود
        /// </summary>
        [EnumMember]
        SmokeDetector = 5,
        /// <summary>
        /// خروجی جانبی
        /// </summary>
        [EnumMember]
        AuxOutput = 6,
    }
}
