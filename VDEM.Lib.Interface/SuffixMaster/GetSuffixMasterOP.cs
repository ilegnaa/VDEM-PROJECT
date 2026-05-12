using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.SuffixMaster
{
    [DataContract]
    public class GetSuffixMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_ENGINE_TYPE> engineType { get; set; }

        [DataMember]
        public List<TB_M_BRAND_NAME> brandName { get; set; }

        [DataMember]
        public List<TB_M_TRANSMISSION_TYPE> transmissionType { get; set; }

        [DataMember]
        public List<TB_M_DRIVE_TYPE> driveType { get; set; }

        [DataMember]
        public List<TB_M_HANDLE_TYPE> handleType { get; set; }

        [DataMember]
        public List<TB_M_FUEL_TYPE> fuelType { get; set; }

        [DataMember]
        public List<TB_M_GRADE_TYPE> gradeType { get; set; }

        [DataMember]
        public List<TB_M_DESTINATION> destination { get; set; }

        [DataMember]
        public List<TB_M_EMISSION_TYPE> emissionType { get; set; }

        [DataMember]
        public List<TB_M_SEAT_MASTER> seatType { get; set; }

        public GetSuffixMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            engineType = new List<TB_M_ENGINE_TYPE>();
            brandName = new List<TB_M_BRAND_NAME>();
            transmissionType = new List<TB_M_TRANSMISSION_TYPE>();
            driveType = new List<TB_M_DRIVE_TYPE>();
            handleType = new List<TB_M_HANDLE_TYPE>();
            fuelType = new List<TB_M_FUEL_TYPE>();
            gradeType = new List<TB_M_GRADE_TYPE>();
            destination = new List<TB_M_DESTINATION>();
            emissionType = new List<TB_M_EMISSION_TYPE>();
            seatType = new List<TB_M_SEAT_MASTER>();
        }
    }
}
