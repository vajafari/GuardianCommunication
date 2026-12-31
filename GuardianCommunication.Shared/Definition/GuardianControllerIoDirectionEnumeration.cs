using System.Runtime.Serialization;

namespace GuardianCommunication.Shared.Definition
{
    /// <summary>
    /// جهت پورت ورودی/خروجی برد کنترلر گاردین - هم‌شماره با گاردین؛ معادل io_direction
    /// </summary>
    [DataContract]
    public enum GuardianControllerIoDirectionEnumeration : short
    {
        /// <summary>
        /// ورودی؛ برد وضعیت پورت را می‌خواند
        /// </summary>
        [EnumMember]
        Input = 1,
        /// <summary>
        /// خروجی؛ برد پورت را روشن و خاموش می‌کند
        /// </summary>
        [EnumMember]
        Output = 2,
    }
}
