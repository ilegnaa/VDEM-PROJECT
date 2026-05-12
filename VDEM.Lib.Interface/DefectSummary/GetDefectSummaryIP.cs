using Microsoft.AppCenter.Channel;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.DefectSummary
{
    [DataContract]
    public class GetDefectSummaryIP : InputDto
    {
        [DataMember]
        public int lineID { get; set; }
        [DataMember]
        public int groupID { get; set; }
        [DataMember]
        public int processID { get; set; }
        [DataMember]
        public int userDivID { get; set; }
        [DataMember]
        public int selectedDivID { get; set; }
        [DataMember]
        public int userShopID { get; set; }
        [DataMember]
        public int selectedShopID { get; set; }
        [DataMember]
        public bool OnShopSelected { get; set; }
        [DataMember]
        public bool ByShopSelected { get; set; }
        [DataMember]
        public bool isSubAssy { get; set; }
        [DataMember]
        public int isInspectionProcess { get; set; }

        public GetDefectSummaryIP()
        {
            lineID = 0;
            groupID = 0;
            processID = 0;
            userShopID = 0;
            selectedDivID = 0;
            userDivID = 0;
            selectedShopID = 0;
            OnShopSelected = false;
            ByShopSelected = false;
            isSubAssy = false;
            isInspectionProcess = 0;

        }
    }
}
