using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.InspCheckItemMaster
{
    [DataContract]
    public class GetInspCheckItemListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_INSP_CHECKITEM> inspCheckItemMaster { get; set; }

        [DataMember]
        public List<CheckGroupPresnt> isGroupPresent { get; set; }
        [DataMember]
        public List<CheckCommunicationPresnt> isCommunication1 { get; set; }
        [DataMember]
        public List<CheckCommunicationPresnt> isCommunication2 { get; set; }

        [DataMember]
        public List<CheckCommunicationPresnt> isCommunication3 { get; set; }
        [DataMember]
        public List<CheckCommunicationPresnt> isCommunication4 { get; set; }

        [DataMember]
        public List<CheckCommunicationPresnt> isCommunication5 { get; set; }


        [DataMember]
        public int RowCount { get; set; }

        [DataMember]
        public List<string> checkItems { get; set; }

        public GetInspCheckItemListOP()
        {
            inspCheckItemMaster = new List<TB_M_INSP_CHECKITEM>();
            isGroupPresent = new List<CheckGroupPresnt>();
            isCommunication1 = new List<CheckCommunicationPresnt>();
            isCommunication2 = new List<CheckCommunicationPresnt>();
            isCommunication3 = new List<CheckCommunicationPresnt>();
            isCommunication4 = new List<CheckCommunicationPresnt>();
            isCommunication5 = new List<CheckCommunicationPresnt>();
            RowCount = 0;
            checkItems = new List<string>();
        }
    }

    public class CheckGroupPresnt
    {
        public decimal pkId { get; set; }
   
        public bool isPresent { get; set; }

        public CheckGroupPresnt()
        {
            isPresent = false;
            pkId = 0;
        }
    }
    public class CheckCommunicationPresnt
    {
        public decimal pkId { get; set; }

        public bool isPresent { get; set; }

        public CheckCommunicationPresnt()
        {
            isPresent = false;
            pkId = 0;
        }
    }

}
