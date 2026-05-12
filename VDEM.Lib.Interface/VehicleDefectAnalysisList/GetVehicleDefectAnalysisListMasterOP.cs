using System.Collections.Generic;
using System.Runtime.Serialization;
using VDEM.Lib.Database;

namespace VDEM.Lib.Interface.VehicleDefectAnalysisList
{
    [DataContract]
    public class GetVehicleDefectAnalysisListMasterOP : OutputDto
    {
        [DataMember]
        public List<TB_M_PLANT_MASTER> plantMaster { get; set; }

        [DataMember]
        public List<TB_M_SYSTEM_MASTER> systemMaster { get; set; }

        [DataMember]
        public List<TB_M_VEH_FUNCTION_MASTER> vehiclefunctionMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_MASTER> modelMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_MASTER> shiftMaster { get; set; }

        [DataMember]
        public List<TB_M_SHIFT_TIMING_MASTER> shifttimingMaster { get; set; }

        [DataMember]
        public List<TB_M_ZONE_MASTER> zoneMaster { get; set; }

        [DataMember]
        public List<TB_M_SUFFIX_MASTER> suffixMaster { get; set; }

        [DataMember]
        public List<TB_M_BRAND_NAME> brandMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RANK_MASTER> rankMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_CATAGORY_MASTER> categoryMaster { get; set; }

        [DataMember]
        public List<TB_M_AREA_MAIN> areaMainMaster { get; set; }
        
        [DataMember]
        public List<TB_M_AREA_MASTER> areaMaster { get; set; }

        [DataMember]
        public List<TB_M_MODEL_COLOR> colorMaster { get; set; }

        [DataMember]
        public List<TB_M_DEFECT_RESP_MASTER> respMaster { get; set; }

        [DataMember]
        public List<TB_M_LINE_MASTER> lineMaster { get; set; }

        [DataMember]
        public List<TB_M_KATASHIKI_MASTER> katashikiMaster { get; set; }

        [DataMember]
        public List<TB_M_PROCESS_MASTER> processMaster { get; set; }

        [DataMember]
        public List<TB_M_ENGINE_TYPE> engineMaster { get; set; }
        [DataMember]
        public List<TB_M_TRANSMISSION_TYPE> transmissionMaster { get; set; }

        [DataMember]
        public List<TB_M_DRIVE_TYPE> driveMaster { get; set; }

        [DataMember]
        public List<TB_M_HANDLE_TYPE> handleMaster { get; set; }

        [DataMember]
        public List<TB_M_FUEL_TYPE> fuelMaster { get; set; }

        [DataMember]
        public List<TB_M_GRADE_TYPE> gradeMaster { get; set; }

        [DataMember]
        public List<TB_M_DESTINATION> destinationMaster { get; set; }

        [DataMember]
        public List<TB_M_EMISSION_TYPE> emissionMaster { get; set; }
        
        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> manualMaster { get; set; }

        [DataMember]
        public List<TB_M_MANUAL_SFX_MAP> tmpMaster { get; set; }

        [DataMember]
        public List<CheckItem_Master> CheckItem { get; set; }

        [DataMember]
        public List<SpecItem_Master> SpecItem { get; set; }

        [DataMember]
        public List<TB_M_CALENDER_MASTER> Calendermaster { get; set; }

        [DataMember]
        public List<TB_M_DIVISION_MASTER> divisionMaster { get; set; }

        public GetVehicleDefectAnalysisListMasterOP()
        {
            plantMaster = new List<TB_M_PLANT_MASTER>();
            systemMaster = new List<TB_M_SYSTEM_MASTER>();
            vehiclefunctionMaster = new List<TB_M_VEH_FUNCTION_MASTER>();
            modelMaster = new List<TB_M_MODEL_MASTER>();
            shiftMaster = new List<TB_M_SHIFT_MASTER>();
            zoneMaster = new List<TB_M_ZONE_MASTER>();
            brandMaster = new List<TB_M_BRAND_NAME>();
            suffixMaster = new List<TB_M_SUFFIX_MASTER>();
            rankMaster = new List<TB_M_DEFECT_RANK_MASTER>();
            categoryMaster = new List<TB_M_DEFECT_CATAGORY_MASTER>();
            areaMainMaster = new List<TB_M_AREA_MAIN>();
            colorMaster = new List<TB_M_MODEL_COLOR>();
            respMaster = new List<TB_M_DEFECT_RESP_MASTER>();
            lineMaster = new List<TB_M_LINE_MASTER>();
            katashikiMaster = new List<TB_M_KATASHIKI_MASTER>();
            processMaster = new List<TB_M_PROCESS_MASTER>();
            engineMaster = new List<TB_M_ENGINE_TYPE>();
            transmissionMaster = new List<TB_M_TRANSMISSION_TYPE>();
            driveMaster = new List<TB_M_DRIVE_TYPE>();
            handleMaster = new List<TB_M_HANDLE_TYPE>();
            fuelMaster = new List<TB_M_FUEL_TYPE>();
            gradeMaster = new List<TB_M_GRADE_TYPE>();
            destinationMaster = new List<TB_M_DESTINATION>();
            emissionMaster = new List<TB_M_EMISSION_TYPE>();
            
            manualMaster = new List<TB_M_MANUAL_SFX_MAP>();
            tmpMaster = new List<TB_M_MANUAL_SFX_MAP>();
            CheckItem = new List<CheckItem_Master>();
            areaMaster = new List<TB_M_AREA_MASTER>();
            SpecItem = new List<SpecItem_Master>();
            Calendermaster = new List<TB_M_CALENDER_MASTER>();
            divisionMaster = new List<TB_M_DIVISION_MASTER>();
        }
    }

    public class CheckItem_Master
    {
        public string PkID { get; set; }
        public string vehAreaMain { get; set; }
        public string inspCheckItem { get; set; }
        public string mfgLine { get; set; }
        public string mfgProcess { get; set; }

        public CheckItem_Master()
        {
            PkID = string.Empty;
            vehAreaMain = string.Empty;
            inspCheckItem = string.Empty;
            mfgLine = string.Empty;
            mfgProcess = string.Empty;
        }
    }

    public class SpecItem_Master
    {
        public string PkID { get; set; }
        public string vehAreaMain { get; set; }
        public string specItem { get; set; }
        public string mfgLine { get; set; }
        public string mfgProcess { get; set; }

        public SpecItem_Master()
        {
            PkID = string.Empty;
            vehAreaMain = string.Empty;
            specItem = string.Empty;
            mfgLine = string.Empty;
            mfgProcess = string.Empty;
        }
    }
}