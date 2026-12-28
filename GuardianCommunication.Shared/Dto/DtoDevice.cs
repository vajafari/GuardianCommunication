using GuardianCommunication.Shared.Definition;
using GuardianCommunication.Shared.ExtensionsAndUtilities;
using GuardianCommunication.Shared.HardwareDefinition;
using System;

namespace GuardianCommunication.Shared.Dto
{
    public class DtoDevice : DtoDatabaseEntityBase
    {
        public int DeviceNumber { get; set; }
        public Guid DeviceTypeId { get; set; }
        /// <summary>
        /// ساختمان محل نصب دستگاه
        /// </summary>
        public Guid BuildingId { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public string SerialNumber { get; set; }
        public string DevicePassword { get; set; }
        public DeviceConnectionModeEnumeration ConnectionMode { get; set; }
        public ConnectionTypeEnumeration ConnectionType { get; set; }
        public string DeviceIp { get; set; }
        public string DeviceSettingInJson { get; set; }
        public int? TcpPort { get; set; }
        /// <summary>
        /// زمان انتظار اتصال به دستگاه به میلی ثانیه، مثل فرم دستگاه گاردین
        /// </summary>
        public int ConnectTimeout { get; set; }
        /// <summary>
        /// دربی که این دستگاه ریدر آن است؛ برد و دستگاهی که ریدر هیچ دربی نیست درب ندارد
        /// </summary>
        public Guid? DoorId { get; set; }
        public int DeviceTypeNumber { get; set; }
        public ProducerEnumeration ProducerNumber { get; set; }
        public SdkVersionEnumeration SdkVersion { get; set; }
        public short DeviceTypeCode { get; set; }
        public EnrollStandardEnumeration EnrollStandard { get; set; }
        public bool HasFingerPrint { get; set; }
        public bool HasFace { get; set; }
        public bool HasVisiblelight { get; set; }
        public bool HasRfReader { get; set; }
        public bool HasPalm { get; set; }
        public bool HasIris { get; set; }
        public string DeviceDescription { get; set; }
        /// <summary>
        /// منطقه زمانی دستگاه با همان عددی که در گاردین ثبت شده است (مثلا ۳۳۰ برای تهران)
        /// </summary>
        public int TimeZone { get; set; }

        /// <summary>
        /// شناسه IANA منطقه زمانی دستگاه (مثلا Asia/Tehran). برای عددی که در فهرست نیست خالی است
        /// </summary>
        public string IanaTimeZoneId => ServiceConstants.DeviceIanaTimeZoneIds.TryGetValue(TimeZone, out var ianaTimeZoneId) ? ianaTimeZoneId : null;


        private DtoDeviceSettings _deviceSettings;
        public DtoDeviceSettings DeviceSettings
        {
            get
            {
                if (_deviceSettings == null && DeviceSettingInJson.IsNotNullOrEmpty())
                {
                    _deviceSettings = ObjectHelper.DeserializeAsJson<DtoDeviceSettings>(DeviceSettingInJson)
                                      ?? new DtoDeviceSettings();
                }
                return _deviceSettings;
            }
            set => _deviceSettings = value;
        }


    }
}
