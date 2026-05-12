using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.ModelColorMaster
{
    [DataContract]
    public class GetModelColorMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_MODEL_COLOR> modelColorMaster { get; set; }

        [DataMember]
        public List<TB_M_COLOR_MASTER> colorCodes { get; set; }

        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<ColorCode> colorList { get; set; }

        public GetModelColorMasterOP()
        {
            modelColorMaster = new List<TB_M_MODEL_COLOR>();
            colorCodes = new List<TB_M_COLOR_MASTER>();
            plantMaster = new List<TB_M_PLANT_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            colorList = new List<ColorCode>();
        }

    }
    public class ColorCode
    {
        public string vehColorCode { get; set; }
        public string vehSuffixCode { get; set; }
        public string VehkatashikiCode { get; set; }
        public string PK_ID_PLANT { get; set; }
    }

}
