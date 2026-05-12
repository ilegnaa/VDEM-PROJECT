using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.ShopDefectCount
{
    [DataContract]
    public class GetShopDefectCountIP : InputDto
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
        public bool IsSubAssy { get; set; }
        [DataMember]
        public int isInspectionProcess { get; set; }




        public GetShopDefectCountIP()
        {
            userDivID = 0;
            userShopID = 0;
            lineID = 0;
            groupID = 0;
            processID = 0;
            OnShopSelected = false;
            ByShopSelected = false;
            IsSubAssy = false;
            isInspectionProcess = 0;

        }
    }
}
