namespace GuardianCommunication.Shared.Definition
{
    /// <summary>
    /// کاربری درب، با همان عددهای گاردین.
    /// همین عدد با نام door_type به برد فرستاده می شود و منطق برد برای هر کاربری فرق دارد
    /// </summary>
    public enum DoorUsageEnumeration : short
    {
        /// <summary>
        /// ورود و خروج اشخاص
        /// </summary>
        Normal = 1,

        /// <summary>
        /// آسانسور
        /// </summary>
        Elevator = 2,

        /// <summary>
        /// پارکینگ. برد فقط برای تردد همین درب از سرور اجازه می گیرد
        /// </summary>
        Parking = 3,
    }
}
