using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.VehicleSummary
{
        [DataContract]
        public class GetVehicleSummaryIP : InputDto
        {
            [DataMember]
            public int lineID { get; set; }
            [DataMember]
            public int processID { get; set; }
            [DataMember]
            public int groupID { get; set; }
            [DataMember]
            public int userDivID { get; set; }
            [DataMember]
            public int userShopID { get; set; }
            [DataMember]
            public bool OnShopSelected { get; set; }
            [DataMember]
            public bool ByShopSelected { get; set; }
            [DataMember]
            public int selectedShopID { get; set; }
            [DataMember]
            public int selectedDivID { get; set; }
            [DataMember]
            public bool IsSubAssy { get; set; }
            [DataMember]
            public int isInspectionProcess { get; set; }




        public GetVehicleSummaryIP()
            {
                userDivID = 0;
                userShopID = 0;
                lineID = 0;
                groupID = 0;
                processID = 0;
                OnShopSelected = false;
                ByShopSelected = false;
                selectedShopID = 0;
                selectedDivID = 0;
                IsSubAssy = false;
             isInspectionProcess = 0;

            }
        }
    
}
