using System;
using System.Runtime.Serialization;

namespace GuardianCommunication.Shared.CommunicationModels
{
    /// <summary>
    /// یک طبقه آسانسور درب آسانسور؛ دسترسی‌ها فقط شناسه طبقه را دارند و برد شماره سخت‌افزاری را از همین فهرست پیدا می‌کند
    /// </summary>
    [DataContract]
    public class GuardianControllerHardwareConfigElevatorFloorModel
    {
        /// <summary>
        /// شناسه طبقه در گاردین
        /// </summary>
        [DataMember]
        public Guid Id { get; set; }

        /// <summary>
        /// شماره خروجی طبقه روی سخت‌افزار آسانسور
        /// </summary>
        [DataMember]
        public int HardwareFloorNumber { get; set; }

        [DataMember]
        public string Title { get; set; }

        /// <summary>
        /// دکمه طبقه همیشه و بدون کارت آزاد است
        /// </summary>
        [DataMember]
        public bool IsAlwaysFree { get; set; }
    }
}
