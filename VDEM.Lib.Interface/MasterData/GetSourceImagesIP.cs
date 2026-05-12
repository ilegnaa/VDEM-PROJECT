using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.MasterData
{
    [DataContract]
    public class GetSourceImagesIP : InputDto
    {
        [DataMember]
        public int imageCount { get; set; }
        [DataMember]
        public string plantCode { get; set; }
        [DataMember]
        public int pk_id_Division { get; set; }
        public GetSourceImagesIP()
        {
            userId = string.Empty;
            source = string.Empty;
            deviceId = string.Empty;
            imageCount = 0;
            plantCode = string.Empty;
            pk_id_Division = 0;
            deviceId = string.Empty;
        }
    }
}
