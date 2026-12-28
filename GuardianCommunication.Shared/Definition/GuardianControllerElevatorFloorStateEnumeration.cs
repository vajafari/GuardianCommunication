using System.Runtime.Serialization;

namespace GuardianCommunication.Shared.Definition
{
    /// <summary>
    /// حالت طبقه آسانسور در فرمان طبقه - هم‌شماره با گاردین؛ عددها همان عددهای فرمان درب هستند.
    /// حالت آزاد و قفل تا فرمان «عادی» می‌ماند
    /// </summary>
    [DataContract]
    public enum GuardianControllerElevatorFloorStateEnumeration : short
    {
        /// <summary>
        /// آزاد: دکمه طبقه برای همه و بدون کارت کار می‌کند
        /// </summary>
        [EnumMember]
        Free = 2,
        /// <summary>
        /// قفل: دکمه طبقه برای هیچ کس کار نمی‌کند
        /// </summary>
        [EnumMember]
        Locked = 3,
        /// <summary>
        /// عادی: طبقه دوباره از «همیشه آزاد»، تقویم درب و دسترسی‌ها پیروی می‌کند
        /// </summary>
        [EnumMember]
        Normal = 4,
    }
}
