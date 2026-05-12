using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UnderBodyProcess
{
    [DataContract]
    public class GetUnderBodyQRCodeOP : OutputDto
    {
        [DataMember]
        public TB_M_UNDERBODY_PROCESS_VEHICLES vehicleData { get; set; }

        [DataMember]
        public string selectedRange { get; set; }

        [DataMember]
        public string AssyNo { get; set; }

        [DataMember]
        public string BodyNo { get; set; }

        [DataMember]
        public string VinNo { get; set; }

        public GetUnderBodyQRCodeOP()
        {
            vehicleData = new TB_M_UNDERBODY_PROCESS_VEHICLES();
            selectedRange = string.Empty;
            AssyNo = string.Empty;
            BodyNo = string.Empty;
            VinNo = string.Empty;
        }
    }
}