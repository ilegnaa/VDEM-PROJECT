using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;


namespace VDEM.Lib.Interface.Notification
{
    [DataContract]
    public class DeviceTokenIP : InputDto
    {
        [DataMember]
        public int lineId { get; set; }
        [DataMember]
        public int grpId { get; set; }
        [DataMember]
        public int processId { get; set; }
        [DataMember]
        public string deviceToken { get; set; }
        [DataMember]
        public int divisionId { get; set; }
        [DataMember]
        public string userId { get; set; }
        [DataMember]
        public string deviceId { get; set; }
        [DataMember]
        public bool is_Active { get; set; }
        [DataMember]
        public bool is_Qg_Pending { get; set; }
        [DataMember]
        public int shopId { get; set; }
        public DeviceTokenIP()
        {
            lineId = 0;
            grpId = 0;
            processId = 0;
            deviceToken = string.Empty;
            divisionId = 0;
            userId = string.Empty;
            deviceId = string.Empty;
            is_Active = false;
            is_Qg_Pending = false;
            shopId = 0;
        }

    }
   
}
