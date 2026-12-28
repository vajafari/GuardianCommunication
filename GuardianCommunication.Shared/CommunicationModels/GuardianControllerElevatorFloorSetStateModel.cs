using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using GuardianCommunication.Shared.Definition;

namespace GuardianCommunication.Shared.CommunicationModels
{
    /// <summary>
    /// فرمان طبقه‌های آسانسور روی یک درب آسانسور برد کنترلر گاردین
    /// </summary>
    [DataContract]
    public class GuardianControllerElevatorFloorSetStateModel
    {
        /// <summary>
        /// شناسه دستگاه
        /// </summary>
        [DataMember]
        public Guid DeviceId { get; set; }

        /// <summary>
        /// شناسه درب آسانسور در گاردین
        /// </summary>
        [DataMember]
        public Guid DoorId { get; set; }

        /// <summary>
        /// شناسه طبقه‌ها در گاردین
        /// </summary>
        [DataMember]
        public List<Guid> ElevatorFloorIds { get; set; }

        /// <summary>
        /// حالت تازه طبقه‌ها
        /// </summary>
        [DataMember]
        public GuardianControllerElevatorFloorStateEnumeration State { get; set; }
    }
}
