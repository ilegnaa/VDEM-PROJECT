using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.HenkathenMaster
{
    [DataContract]
    public class GetHenkatenListOP:OutputDto
    {
        [DataMember]
        public List<HenkatenDetailsList> henkatenListDetails = new List<HenkatenDetailsList>();


        public GetHenkatenListOP()
        {
            henkatenListDetails = new List<HenkatenDetailsList>();
        }
        public class HenkatenVehicleInfo
        {
            public List<string> VehicleVins { get; set; }
            public int TotalRegisteredVehicles { get; set; }
            public int KakuVehicles { get; set; }

            public HenkatenVehicleInfo()
            {
                VehicleVins = new List<string>();
                TotalRegisteredVehicles = 0;
                KakuVehicles = 0;
            }
        }

        public class HenkatenDetailsList
        {
            public decimal PK_ID { get; set; }
            public string Henkaten_RegNo { get; set; }
            public bool? HenkatenStatus { get; set; }
            public string HenkatenDesc { get; set; }
            public string RegShopLineProcess { get; set; }
            public string HenkatenCategory { get; set; }
            public string HenkatenCondition { get; set; }
            public string HenkatenAction { get; set; }
            public string RiskStatus { get; set; }
            //public string ActionDescription { get; set; }
            public string StartVIN_SUBNO { get; set; }
            public DateTime? StartRegdate { get; set; }
            public string StartRegshift { get; set; }
            public string StartRegby { get; set; }
            public string EndVIN_SUBNO { get; set; }
            public DateTime? EndtRegdate { get; set; }
            public string EndRegshift { get; set; }
            public string EndRegby { get; set; }
            public int TotalVehicles { get; set; }
            public int kakuvehicles { get; set; }
            public bool IsSubassy { get; set; }

            public HenkatenDetailsList()
            {
                PK_ID = 0;
                Henkaten_RegNo = string.Empty;
                HenkatenStatus = false;
                HenkatenDesc = string.Empty;
                RegShopLineProcess = string.Empty;
                HenkatenCategory = string.Empty;
                HenkatenCondition = string.Empty;
                HenkatenAction = string.Empty;
                RiskStatus = string.Empty;
               // ActionDescription = String.Empty;
                StartVIN_SUBNO = string.Empty;
                StartRegdate = new DateTime();
                StartRegshift = string.Empty;
                StartRegby= string.Empty;
                EndVIN_SUBNO = string.Empty;
                EndtRegdate = new DateTime();
                EndRegshift = string.Empty;
                EndRegby = string.Empty;
                TotalVehicles = 0;
                kakuvehicles = 0;
                IsSubassy = false;
            }

        }

       

    }
}
