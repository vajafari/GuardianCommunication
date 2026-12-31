using System;
using GuardianCommunication.Shared.Definition;

namespace GuardianCommunication.Shared.Dto
{
    /// <summary>
    /// رله برد
    /// </summary>
    public class DtoGuardianControllerHardwareConfigRelay
    {
        /// <summary>
        /// شناسه در گاردین؛ شناسه ثابت همین قلم روی برد
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// شماره فیزیکی رله روی برد
        /// </summary>
        public int RelayNumber { get; set; }

        public GuardianControllerRelayTypeEnumeration RelayType { get; set; }

        public GuardianControllerContactTypeEnumeration ContactType { get; set; }

        /// <summary>
        /// مدت زمان فعال ماندن رله (ثانیه)؛ خالی یعنی رله به اندازه مدت باز ماندن قفل درب خودش فعال می‌ماند
        /// </summary>
        public int? ActivationDurationInSecond { get; set; }

        public string Title { get; set; }
    }
}
