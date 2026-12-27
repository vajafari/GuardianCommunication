using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace GuardianCommunication.Shared.CommunicationModels
{
    /// <summary>
    /// ارسال یا حذف جداگانه دسترسی‌های موقت روی یک بورد کنترلر گاردین
    /// </summary>
    [DataContract]
    public class GuardianControllerDeviceAndTempAccessesModel
    {
        /// <summary>
        /// شناسه دستگاه
        /// </summary>
        [DataMember]
        public Guid DeviceId { get; set; }

        /// <summary>
        /// دسترسی‌های موقت
        /// </summary>
        [DataMember]
        public List<GuardianControllerTempAccessModel> TempAccesses { get; set; }
    }
}
