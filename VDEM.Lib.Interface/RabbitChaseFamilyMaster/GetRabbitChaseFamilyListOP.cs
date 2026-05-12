using System.Collections.Generic;
using System.Runtime.Serialization;

namespace VDEM.Lib.Interface.RabbitChaseFamilyMaster
{
    [DataContract]
    public class GetRabbitChaseFamilyListOP : OutputDto
    {
        [DataMember]
        public List<RABBITCHASE_FAMILY> rabbitChaseFamilyMaster { get; set; }

        public GetRabbitChaseFamilyListOP()
        {
            rabbitChaseFamilyMaster = new List<RABBITCHASE_FAMILY>();
        }
    }

    public class RABBITCHASE_FAMILY
    {
        public decimal PK_ID { get; set; }
        public string PLANT_NAME { get; set; }
        public string DIVISION_NAME { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string LINE_NAME { get; set; }
        public string FAMILY_NAME { get; set; }
        public string IS_ACTIVE { get; set; }

        public RABBITCHASE_FAMILY()
        {
            PK_ID = 0;
            PLANT_NAME = string.Empty;
            DIVISION_NAME = string.Empty;
            DEPARTMENT_NAME = string.Empty;
            LINE_NAME = string.Empty;
            FAMILY_NAME = string.Empty;
            IS_ACTIVE = string.Empty;
        }
    }
}
