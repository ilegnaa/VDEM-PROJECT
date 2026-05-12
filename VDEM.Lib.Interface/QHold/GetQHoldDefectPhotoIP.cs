using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.Serialization;


namespace VDEM.Lib.Interface.QHold
{
    [DataContract]
    public class GetQHoldDefectPhotoIP : InputDto
    {
        [DataMember]
        public string pkId { get; set; }

        [DataMember]
        public string applicationPath { get; set; }

        [DataMember]
        public string ImagePath { get; set; }

        public GetQHoldDefectPhotoIP()
        {
            pkId = string.Empty;
            applicationPath = string.Empty;
            ImagePath = string.Empty;
        }
    }
}
