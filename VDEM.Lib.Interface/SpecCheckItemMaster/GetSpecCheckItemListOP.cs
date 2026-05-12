using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SpecCheckItemMaster
{
    [DataContract]
    public class GetSpecCheckItemListOP : OutputDto
    {
        [DataMember]
        public List<TB_M_SPEC_CHECKLIST_MASTER> specCheckItemMaster { get; set; }

        [DataMember]
        public List<CheckConditionPresnt> isGroupPresent { get; set; }
        [DataMember]
        public List<CheckSpecCommunicationPresnt> isCommunication1 { get; set; }
        [DataMember]
        public List<CheckSpecCommunicationPresnt> isCommunication2 { get; set; }

        [DataMember]
        public List<CheckSpecCommunicationPresnt> isCommunication3 { get; set; }
        [DataMember]
        public List<CheckSpecCommunicationPresnt> isCommunication4 { get; set; }

        [DataMember]
        public List<CheckSpecCommunicationPresnt> isCommunication5 { get; set; }
        [DataMember]
        public int RowCount { get; set; }

        public GetSpecCheckItemListOP()
        {
            specCheckItemMaster = new List<TB_M_SPEC_CHECKLIST_MASTER>();
            isGroupPresent = new List<CheckConditionPresnt>();
            isCommunication1 = new List<CheckSpecCommunicationPresnt>();
            isCommunication2 = new List<CheckSpecCommunicationPresnt>();
            isCommunication3 = new List<CheckSpecCommunicationPresnt>();
            isCommunication4 = new List<CheckSpecCommunicationPresnt>();
            isCommunication5 = new List<CheckSpecCommunicationPresnt>();
            RowCount = 0;
        }
    }

    public class CheckConditionPresnt
    {
        public decimal pkId { get; set; }

        public bool isPresent { get; set; }

        public CheckConditionPresnt()
        {
            isPresent = false;
            pkId = 0;
        }
    }

    public class CheckSpecCommunicationPresnt
    {
        public decimal pkId { get; set; }

        public bool isPresent { get; set; }

        public CheckSpecCommunicationPresnt()
        {
            isPresent = false;
            pkId = 0;
        }
    }
}
