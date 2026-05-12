using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.UnderBodyProcess
{
    [DataContract]
    public class GetUnderBodyQRCodeIP : InputDto
    {
        [DataMember]
        public string lineCd { get; set; }

        [DataMember]
        public string prsCd { get; set; }

        [DataMember]
        public int rangeCd { get; set; }

        [DataMember]
        public int P1_VEH_QRCodeStart { get; set; }

        [DataMember]
        public int P1_P2_VEH_QRCodeEnd { get; set; }

        [DataMember]
        public int P2_VEH_QRCodeStart { get; set; }

        [DataMember]
        public int P1_P2_VEH_BodyQRCodeEnd { get; set; }

        [DataMember]
        public int P1VehicleInfoCodeLength { get; set; }
        [DataMember]
        public int P1VehInfoKatashikiLength { get; set; }
        public GetUnderBodyQRCodeIP()
        {
            lineCd = string.Empty;
            prsCd = string.Empty;
            rangeCd = 0;
            P1_VEH_QRCodeStart = 0;
            P1_P2_VEH_QRCodeEnd = 0;
            P2_VEH_QRCodeStart=0;
            P1_P2_VEH_BodyQRCodeEnd = 0;
            P1VehicleInfoCodeLength = 0;
            P1VehInfoKatashikiLength = 0;
        }
    }
}
