using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace VDEM.Lib.Interface.DefectDetailsInlineRepair
{
    [DataContract]
    public class PostDefectDetailsInlineRepairOP : OutputDto
    {
        [DataMember]
        public string BODY_NO { get; set; }

        [DataMember]
        public string VIN { get; set; }

        [DataMember]
        public string ASSEMBLY_SEQ_NO { get; set; }

        [DataMember]
        public string SUFFIX_CD { get; set; }

        [DataMember]
        public string COLOR_CD { get; set; }

        [DataMember]
        public string CREATED_BY { get; set; }
        [DataMember]
        public string CREATED_DATE { get; set; }


        [DataMember]
        public string DEFECT_NO { get; set; }

        [DataMember]
        public string DEFECT_DESCRIPTION { get; set; }

        [DataMember]
        public string INSPECTION_CHECK_ITEM { get; set; }

        [DataMember]
        public string ABNORMILITY_CONDITION { get; set; }

        [DataMember]
        public string VEHICLE_AREA { get; set; }

        [DataMember]
        public string DEFECT_RANK { get; set; }

        [DataMember]
        public string DEFECT_RESP_SHOP { get; set; }

        [DataMember]
        public string DEFECT_CATAGORY { get; set; }

        [DataMember]
        public string DEFECT_PHOTO_PATH { get; set; }
        [DataMember]
        public string PROCESS_NAME { get; set; }
        [DataMember]
        public bool IS_VEHICLE_IN_QI { get; set; }
        [DataMember]
        public int DECLARATION_TYPE { get; set; }
        [DataMember]
        public int PK_ID_CHECKITEM { get; set; }
        [DataMember]
        public string SPEC_CONDITION { get; set; } 
        [DataMember]
        public string PHOTO_PATH { get; set; } 
        [DataMember]
        public string SPEC_CHECK_ITEM_NAME { get; set; }
        [DataMember]
        public string SUB_ASSEMBLY_PART_NUMBER { get; set; }
        [DataMember]
        public string SPEC_CONDITION_LABEL { get; set; }
        [DataMember]
        public string ACTUAL_CONDITION { get; set; }
        [DataMember]
        public decimal PK_ID_SUB_ASSY_PART { get; set; }
        [DataMember]
        public decimal PK_ID_PROCESS { get; set; }


        public PostDefectDetailsInlineRepairOP()
        {
            BODY_NO = string.Empty;
            VIN = string.Empty;
            ASSEMBLY_SEQ_NO = string.Empty;
            SUFFIX_CD = string.Empty;
            COLOR_CD = string.Empty;
            CREATED_BY = string.Empty;
            CREATED_DATE = string.Empty;
            DEFECT_NO = string.Empty;
            DEFECT_DESCRIPTION = string.Empty;
            INSPECTION_CHECK_ITEM = string.Empty;
            ABNORMILITY_CONDITION = string.Empty;
            VEHICLE_AREA = string.Empty;
            DEFECT_RANK = string.Empty;
            DEFECT_RESP_SHOP = string.Empty;
            DEFECT_CATAGORY = string.Empty;
            DEFECT_PHOTO_PATH = string.Empty;
            PROCESS_NAME = string.Empty;
            IS_VEHICLE_IN_QI = false;
            DECLARATION_TYPE = 0;
            SUB_ASSEMBLY_PART_NUMBER = string.Empty;
            PK_ID_CHECKITEM = 0;
            SPEC_CONDITION_LABEL = string.Empty;
            ACTUAL_CONDITION = string.Empty;
            PK_ID_SUB_ASSY_PART = 0;
            PK_ID_PROCESS = 0;

        }
    }
}
